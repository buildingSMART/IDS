using DiffMatchPatch;
using Ids;
using SchemaProject.DocAutomation;
using SchemaProject.Helpers;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

class Program
{
	static public int Main(params string[] args)
	{
		// this project depends on the execution of one of the repository targets defined in the /Build folder
		// If this project does not compile, start a terminal in the root folder and execute the `./build CompileSchemaProject` command.
		//
		Console.WriteLine("Hello IDS!");
		var delete_ids_first = args.Any(x => x.Equals("--delete-ids-first"));
		var validate_only = args.Any(x => x.Equals("--validate-only"));
		var update_certification_cases = args.Any(x => x.Equals("--update-certification-cases"));
		var ok = validate_only ? ValidateOnly()
			: update_certification_cases ? UpdateCertificationCases()
			: RegenIDS(delete_ids_first);
		Console.WriteLine("Done");
		return ok ? 0 : 1;
	}

	private static DirectoryInfo? FindTestCasesFolder()
	{
		DirectoryInfo? testCasesFolder = new DirectoryInfo(".");
		Console.WriteLine($"Process started in: {testCasesFolder.FullName}");
		while (testCasesFolder is not null)
		{
			var p = Path.Combine(testCasesFolder.FullName, "Tests");
			DirectoryInfo d = new DirectoryInfo(p);
			if (d.Exists)
				return d;
			testCasesFolder = testCasesFolder.Parent;
		}
		Message("Directory of Test Cases not found. Execution cancelled.", ConsoleColor.Red);
		return null;
	}

	private static bool ValidateOnly()
	{
		var testCasesFolder = FindTestCasesFolder();
		if (testCasesFolder is null)
			return false;
		if (!ValidateTestSuite(testCasesFolder))
			return false;

		// certification-cases.json is a derived artifact: it must match test-suite.json and the files on disk
		var staleError = CertificationCases.CheckUpToDate(testCasesFolder);
		if (staleError is not null)
		{
			Message($"Test suite error: {staleError}", ConsoleColor.Red);
			return false;
		}
		Message($"{CertificationCases.FileName} is up to date.", ConsoleColor.Green);
		return true;
	}

	private static bool UpdateCertificationCases()
	{
		var testCasesFolder = FindTestCasesFolder();
		if (testCasesFolder is null)
			return false;
		if (!ValidateTestSuite(testCasesFolder))
		{
			Message($"{CertificationCases.FileName} not written: fix test-suite.json errors first.", ConsoleColor.Red);
			return false;
		}
		return WriteCertificationCases(testCasesFolder);
	}

	private static bool WriteCertificationCases(DirectoryInfo testCasesFolder)
	{
		var changed = CertificationCases.Write(testCasesFolder, out var caseCount);
		Message(changed
			? $"{CertificationCases.FileName} updated: {caseCount} certification cases."
			: $"{CertificationCases.FileName} unchanged: {caseCount} certification cases.",
			ConsoleColor.Green);
		return true;
	}

	private static bool ValidateTestSuite(DirectoryInfo testCasesFolder)
	{
		var validation = TestSuite.Validate(testCasesFolder);
		foreach (var warning in validation.Warnings)
		{
			Message($"Test suite warning: {warning}", ConsoleColor.DarkYellow);
		}
		foreach (var error in validation.Errors)
		{
			Message($"Test suite error: {error}", ConsoleColor.Red);
		}

		if (validation.IsValid)
		{
			Message($"Test suite valid: {validation.TestCount} tests, {validation.ReferencedIdsCount} unique IDS refs, {validation.ModelCount} IFC models.", ConsoleColor.Green);
		}

		Console.WriteLine("");
		return validation.IsValid;
	}

	private static bool RegenIDS(bool delete_ids_first)
	{
		bool inScript = false;
		string file = "";
		var buffer = new StringBuilder();
		var testCasesFolder = FindTestCasesFolder();
		if (testCasesFolder is null)
			return false;
		Console.WriteLine($"Testcase generation started in: {testCasesFolder.FullName}");
		FileInfo scriptsFile = new FileInfo(Path.Combine(testCasesFolder.FullName, "ids-definitions.md"));
		if (!scriptsFile.Exists)
		{
			Message("Scripts file not found. Execution cancelled.", ConsoleColor.Red);
			return false;
		}

		// reading script
		var allLines = File.ReadAllLines(scriptsFile.FullName);

		// get all IDSs
		var allIDSs = testCasesFolder.GetFiles("*.ids", SearchOption.AllDirectories).Select(f => f.FullName).ToList();
		if (delete_ids_first)
		{
			foreach (var item in allIDSs)
			{
				File.Delete(item);
			}
		}
		var newIDSs = new List<string>();

		// Regenerate IDSs
		var title = "";
		var firstLine = true;
		foreach (var line in allLines)
		{
			if (line.StartsWith("``` ids "))
			{
				file = line.Substring(8);
				file = file.Replace(@"\", "/");
				inScript = true;
				buffer = new StringBuilder();
				firstLine = true;
			}
			else if (line.StartsWith("```") && inScript) // the script is finished
			{
				inScript = false;
				var fName = Path.Combine(testCasesFolder.FullName, file);
				FileInfo fInfo = new FileInfo(fName);
				newIDSs.Add(fInfo.FullName);

				var scr = new IdsScript(buffer.ToString());
				var t2 = scr.GetIds();
				IdsHelpers.WriteIds(fInfo.FullName, t2);
			}
			else if (line.StartsWith("### "))
			{
				title = line.Substring(4);
			}
			else if (inScript)
			{
				if (firstLine) // we check that the title matches the section
				{
					if (line.Trim() != title.Trim())
					{
						Message($"- script title mismatch: `{line}` vs `{title}`", ConsoleColor.Red);
					}
					firstLine = false;
				}
				buffer.AppendLine(line);
			}
		}

		// report identified scripts
		Message($"Identified: {newIDSs.Count} IDS scripts.",
			newIDSs.Count == 0 ? ConsoleColor.Red : ConsoleColor.Green
			);

		// extra IDSs not generated from ids-definitions.md
		if (!delete_ids_first)
		{
			foreach (var item in allIDSs.Except(newIDSs))
			{
				string t = IdsHelpers.CreateDiffReportHtml(item);
				var reportFileName = Path.ChangeExtension(item, "html");
				File.WriteAllText(reportFileName, t);
				Console.WriteLine($"Extra IDS report generated: {reportFileName}");
			}
		}

		// Validate test-suite.json against generated IDS files and IFC fixtures,
		// then refresh certification-cases.json (IDS ifcVersion changes alter the triplets)
		if (!ValidateTestSuite(testCasesFolder))
			return false;
		return WriteCertificationCases(testCasesFolder);
	}

	internal static void Message(string v, ConsoleColor messageColor)
	{
		var restore = Console.ForegroundColor;
		Console.ForegroundColor = messageColor;
		if (messageColor == ConsoleColor.Red)
			Console.Error.WriteLine(v);
		else
			Console.WriteLine(v);
		Console.ForegroundColor = restore;
	}
}