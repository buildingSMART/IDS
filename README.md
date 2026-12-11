# Information Delivery Specification (IDS)

<img src="Documentation/UserManual/Graphics/IDS-logo-with-letters.png" alt="IDS Logo" width="300"/>

Computer interpretable XML based standard from buildingSMART to define IFC based Information Delivery Specifications. The repository is collecting use-cases, developing and publishing the XSD including XML examples.

> [!TIP]
> New to GitHub? It is a platform designed to help people collaborate on projects, track changes, discuss improvements, and manage development workflows in a transparent and organised way. It is built on top of the Git distributed version control system. If you're new to GitHub terms like Issue, Pull Request, Commit or Branch, read this: [GitHub Introduction](./.github/GitHub_intro.md).

## Repository structure

The default branch is called `development` and should contain the latest state of the development. Consider it a work-in-progress standard proposal. Version branches are for the maintained release lines of each major and minor version of the standard, for example `ver/1.1.x. See the [Branching policy](./.github/BRANCHING.md).

Files are organised in this project as follows:

├── [Schema/ids.xsd](/Schema/ids.xsd) _- this is where the XSD Schema file is_ \
├── [Documentation](/Documentation) _- this is the source of documentation_ \
│   ├── [Implementation Documentation](/Documentation/implementationDocumentation) \
│   └── [User Manual](/Documentation/User manual) \
├── [Examples](/Examples) - _example files to help use and implement the standard_ \
├── [Tests](/Tests) - _test suit to ensure consistency of implementation_ \
└── [.github](/.github) - _GitHub-specific policies, workflows, configuration, automation, and templates_

## Contribution

Contributions are welcome. All contributors who want to make changes to files need to sign the Contributor License Agreement (CLA). Read more on [Contributing](.github/CONTRIBUTING.md). We also ask all users to follow our [Code of Conduct](./.github/CODE_OF_CONDUCT.md).

## Releases

The versioning of standards follows the SemVer standard: `Major.Minor.Patch`. For example, 1.0.12 is interpreted as the twelfth patch to the first major release, and there are no minor versions.

## Relevant pages

- [buildingsmart.org](https://www.buildingsmart.org/)
- [IFC standard page](https://www.buildingsmart.org/standards/bsi-standards/industry-foundation-classes/)
- [IDS standard page](https://www.buildingsmart.org/standards/bsi-standards/information-delivery-specification-ids/)
- [buildingSMART Forum](https://forums.buildingsmart.org/)
- [Implementer Assembly events](https://www.buildingsmart.org/implementers-assembly/)
- [Software Certification](https://www.buildingsmart.org/compliance/software-certification/)
  
## Copyright & License

© buildingSMART International Ltd.

Different licenses apply to parts of the repository. Read the [License](./LICENSE.md) for more details. Standard releases are licensed under [CC BY-ND 4.0](https://creativecommons.org/licenses/by-nd/4.0/deed.en).
