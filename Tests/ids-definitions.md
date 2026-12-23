# Documentation test cases

This document is the source of truth for generating the IDS specification files in this folder.

All valid IDS implementations must demonstrate identical behaviour against the expected outcomes defined in [`test-suite.json`](test-suite.json).

IDS files are organized in folders by theme (`attribute`, `classification`, `entity`, `ids`, `material`, `partof`, `property`, `restriction`, `tolerance`) and named after their semantic content rather than expected pass/fail outcomes, because a single IDS file can be evaluated against multiple IFC models and schema versions.

Run the `CreateTestCases` build target to regenerate all `.ids` files from this document and validate [`test-suite.json`](test-suite.json).

## attribute

### Boolean attribute IsCritical on IfcTaskTime

``` ids attribute/boolean_attribute_is_critical.ids
Boolean attribute IsCritical on IfcTaskTime
IFC4 IFC4X3_ADD2
Entity: ''IFCTASKTIME''
Requirements:
Attribute: ''IsCritical''
```

### Boolean attribute IsMilestone equals false

``` ids attribute/boolean_is_milestone_false.ids
Boolean attribute IsMilestone equals false
Entity: ''IFCTASK''
Requirements:
Attribute: ''IsMilestone'',''false''
```

### Boolean attribute IsMilestone equals true

``` ids attribute/boolean_is_milestone_true.ids
Boolean attribute IsMilestone equals true
Entity: ''IFCTASK''
Requirements:
Attribute: ''IsMilestone'',''true''
```

### Boolean attribute IsMilestone with uppercase FALSE (invalid)

``` ids attribute/boolean_is_milestone_uppercase_false.ids
Boolean attribute IsMilestone with uppercase FALSE (invalid)
Entity: ''IFCTASK''
Requirements:
Attribute: ''IsMilestone'',''FALSE''
```

### Date attribute EditionDate equals 2022-01-01

``` ids attribute/date_edition_date.ids
Date attribute EditionDate equals 2022-01-01
IFC4 IFC4X3_ADD2
Entity: ''IFCCLASSIFICATION''
Requirements:
Attribute: ''EditionDate'',''2022-01-01''
```

### Derived attribute Dim on IfcCartesianPoint (invalid)

``` ids attribute/derived_attribute_dim.ids
Derived attribute Dim on IfcCartesianPoint (invalid)
Entity: ''IFCCARTESIANPOINT''
Requirements:
Attribute: ''Dim''
```

### Description attribute equals Foobar

``` ids attribute/description_equals_foobar.ids
Description attribute equals Foobar
Entity: ''IFCWALL''
Requirements:
Attribute: ''Description'',''Foobar''
```

### Duration attribute ScheduleDuration on IfcTaskTime

``` ids attribute/duration_attribute_schedule_duration.ids
Duration attribute ScheduleDuration on IfcTaskTime
IFC4 IFC4X3_ADD2
Entity: ''IFCTASKTIME''
Requirements:
Attribute: ''ScheduleDuration''
```

### Duration attribute ScheduleDuration equals PT16H

``` ids attribute/duration_schedule_duration_pt16h.ids
Duration attribute ScheduleDuration equals PT16H
IFC4 IFC4X3_ADD2
Entity: ''IFCTASKTIME''
Requirements:
Attribute: ''ScheduleDuration'',''PT16H''
```

### GlobalId attribute exact string match

``` ids attribute/globalid_exact_string.ids
GlobalId attribute exact string match
Entity: ''IFCWALL''
Requirements:
Attribute: ''GlobalId'',''1hqIFTRjfV6AWq_bMtnZwI''
```

### Identifier attribute exceeding 255 characters

``` ids attribute/identifier_string_over_255_chars.ids
Identifier attribute exceeding 255 characters
IFC4 IFC4X3_ADD2
Entity: ''IFCPERSON''
Requirements:
Attribute: ''Identification'',''123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345_extra_characters''
```

### Integer attribute NumberOfRisers equals 42

``` ids attribute/integer_number_of_risers_42.ids
Integer attribute NumberOfRisers equals 42
IFC4 IFC4X3_ADD2
Entity: ''IFCSTAIRFLIGHT''
Requirements:
Attribute: ''NumberOfRisers'',''42''
```

### Integer attribute NumberOfRisers with decimal 42.0 (invalid)

``` ids attribute/integer_number_of_risers_float_42_0.ids
Integer attribute NumberOfRisers with decimal 42.0 (invalid)
IFC4 IFC4X3_ADD2
Entity: ''IFCSTAIRFLIGHT''
Requirements:
Attribute: ''NumberOfRisers'',''42.0''
```

### Integer attribute matched by pattern with float 42.3 (invalid)

``` ids attribute/integer_pattern_float_42_3.ids
Integer attribute matched by pattern with float 42.3 (invalid)
IFC4 IFC4X3_ADD2
Entity: ''IFCSTAIRFLIGHT''
Requirements:
Attribute: Pattern(''NumberOfRiser(s)?''),''42.3''
```

### Inverse attribute EngagedIn on IfcPerson (invalid)

``` ids attribute/inverse_attribute_engaged_in.ids
Inverse attribute EngagedIn on IfcPerson (invalid)
Entity: ''IFCPERSON''
Requirements:
Attribute: ''EngagedIn''
```

### List attribute RelatingPriorities on IfcRelConnectsPathElements

``` ids attribute/list_attribute_relating_priorities.ids
List attribute RelatingPriorities on IfcRelConnectsPathElements
Entity: ''IFCRELCONNECTSPATHELEMENTS''
Requirements:
Attribute: ''RelatingPriorities''
```

### Value check on list attribute Coordinates (invalid)

``` ids attribute/list_attribute_value_check.ids
Value check on list attribute Coordinates (invalid)
Entity: ''IFCCARTESIANPOINT''
Requirements:
Attribute: ''Coordinates'',''Foobar''
```

### Logical attribute LayerOn on IfcPresentationLayerWithStyle

``` ids attribute/logical_attribute_layer_on.ids
Logical attribute LayerOn on IfcPresentationLayerWithStyle
Entity: ''IFCPRESENTATIONLAYERWITHSTYLE''
Requirements:
Attribute: ''LayerOn''
```

### Name attribute in enumeration Foo or Bar

``` ids attribute/name_enumeration_foo_bar.ids
Name attribute in enumeration Foo or Bar
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',Enumeration(''Foo'',''Bar'')
```

### Attribute name enumeration Name or Description

``` ids attribute/name_enumeration_name_or_description.ids
Attribute name enumeration Name or Description
Entity: ''IFCWALL''
Requirements:
Attribute: Enumeration(''Name'',''Description'')
```

### Name attribute equals Foobar

``` ids attribute/name_equals_foobar.ids
Name attribute equals Foobar
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',''Foobar''
```

### Attribute name pattern on IfcMaterialLayerSet

``` ids attribute/name_pattern_on_material_layer_set.ids
Attribute name pattern on IfcMaterialLayerSet
Entity: ''IFCMATERIALLAYERSET''
Requirements:
Attribute: Pattern(''.*Name.*'')
```

### Non-ASCII characters in Name attribute

``` ids attribute/non_ascii_characters.ids
Non-ASCII characters in Name attribute
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',''♫Don'tÄrgerhôtelЊет''
```

### Invalid attribute name ActingRole on IfcWall (invalid)

``` ids attribute/nonexistent_attribute_acting_role.ids
Invalid attribute name ActingRole on IfcWall (invalid)
Entity: ''IFCWALL''
Requirements:
Attribute: ''ActingRole''
```

### Numeric attribute CountValue on IfcQuantityCount

``` ids attribute/numeric_attribute_count_value.ids
Numeric attribute CountValue on IfcQuantityCount
Entity: ''IFCQUANTITYCOUNT''
Requirements:
Attribute: ''CountValue''
```

### Strict numeric attribute check via inclusive bounds

``` ids attribute/numeric_bounds_restriction_42.ids
Strict numeric attribute check via inclusive bounds
Entity: ''IFCSURFACESTYLEREFRACTION''
Requirements:
Attribute: ''RefractionIndex'',xs:double MinInclusive(''42'') MaxInclusive(''42'')
```

### Numeric attribute enumeration 42 or 43

``` ids attribute/numeric_enumeration_42_43.ids
Numeric attribute enumeration 42 or 43
Entity: ''IFCSURFACESTYLEREFRACTION''
Requirements:
Attribute: ''RefractionIndex'',xs:double Enumeration(''42'',''43'')
```

### Numeric attribute with comma decimal 42,3 (invalid)

``` ids attribute/numeric_format_comma_decimal.ids
Numeric attribute with comma decimal 42,3 (invalid)
Entity: ''IFCSURFACESTYLEREFRACTION''
Requirements:
Attribute: ''RefractionIndex'',''42,3''
```

### Numeric attribute with thousands separator 123,4.5 (invalid)

``` ids attribute/numeric_format_thousands_separator.ids
Numeric attribute with thousands separator 123,4.5 (invalid)
Entity: ''IFCSURFACESTYLEREFRACTION''
Requirements:
Attribute: ''RefractionIndex'',''123,4.5''
```

### Numeric attribute RefractionIndex equals 42

``` ids attribute/numeric_refraction_index_42.ids
Numeric attribute RefractionIndex equals 42
Entity: ''IFCSURFACESTYLEREFRACTION''
Requirements:
Attribute: ''RefractionIndex'',''42''
```

### Numeric attribute RefractionIndex equals 42.0

``` ids attribute/numeric_refraction_index_42_0.ids
Numeric attribute RefractionIndex equals 42.0
Entity: ''IFCSURFACESTYLEREFRACTION''
Requirements:
Attribute: ''RefractionIndex'',''42.0''
```

### Numeric attribute RefractionIndex equals 42.

``` ids attribute/numeric_refraction_index_42_dot.ids
Numeric attribute RefractionIndex equals 42.
Entity: ''IFCSURFACESTYLEREFRACTION''
Requirements:
Attribute: ''RefractionIndex'',''42.''
```

### Numeric attribute in scientific notation 1.2345e3

``` ids attribute/numeric_scientific_lowercase_e.ids
Numeric attribute in scientific notation 1.2345e3
Entity: ''IFCSURFACESTYLEREFRACTION''
Requirements:
Attribute: ''RefractionIndex'',''1.2345e3''
```

### Numeric attribute in scientific notation 1.2345E3

``` ids attribute/numeric_scientific_uppercase_e.ids
Numeric attribute in scientific notation 1.2345E3
Entity: ''IFCSURFACESTYLEREFRACTION''
Requirements:
Attribute: ''RefractionIndex'',''1.2345E3''
```

### Object reference attribute TaskTime on IfcTask

``` ids attribute/object_attribute_task_time.ids
Object reference attribute TaskTime on IfcTask
IFC4 IFC4X3_ADD2
Entity: ''IFCTASK''
Requirements:
Attribute: ''TaskTime''
```

### Value check on object reference attribute TaskTime (invalid)

``` ids attribute/object_attribute_value_check.ids
Value check on object reference attribute TaskTime (invalid)
IFC4 IFC4X3_ADD2
Entity: ''IFCTASK''
Requirements:
Attribute: ''TaskTime'',''Foobar''
```

### Optional Name attribute equals Foobar

``` ids attribute/optional_name_equals_foobar.ids
Optional Name attribute equals Foobar
Entity: ''IFCWALL''
Requirements:
Attribute: Optional,''Name'', ''Foobar''
```

### Prohibited Name attribute on IfcWall

``` ids attribute/prohibited_name.ids
Prohibited Name attribute on IfcWall
IFC2X3 IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Attribute: Prohibited,''Name''
```

### Required Name attribute on IfcWall

``` ids attribute/required_name.ids
Required Name attribute on IfcWall
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name''
```

### Select attribute DiffuseColour on IfcSurfaceStyleRendering

``` ids attribute/select_attribute_diffuse_colour.ids
Select attribute DiffuseColour on IfcSurfaceStyleRendering
Entity: ''IFCSURFACESTYLERENDERING''
Requirements:
Attribute: ''DiffuseColour''
```

### Value check on select attribute DiffuseColour (invalid)

``` ids attribute/select_attribute_value_check.ids
Value check on select attribute DiffuseColour (invalid)
Entity: ''IFCSURFACESTYLERENDERING''
Requirements:
Attribute: ''DiffuseColour'',''Foobar''
```

### Set attribute LayerStyles on IfcPresentationLayerWithStyle

``` ids attribute/set_attribute_layer_styles.ids
Set attribute LayerStyles on IfcPresentationLayerWithStyle
Entity: ''IFCPRESENTATIONLAYERWITHSTYLE''
Requirements:
Attribute: ''LayerStyles''
```

## classification

### IfcBeam requires classification value 2 (subreference match)

``` ids classification/beam_any_system_value_2.ids
IfcBeam requires classification value 2 (subreference match)
Entity: ''IFCBEAM''
Requirements:
Classification: Pattern(''\w+''),''2''
```

### IfcBeam requires classification system Foobar

``` ids classification/beam_system_foobar.ids
IfcBeam requires classification system Foobar
Entity: ''IFCBEAM''
Requirements:
Classification: ''Foobar''
```

### IfcBeam requires classification value matching 1.*

``` ids classification/beam_value_pattern_1.ids
IfcBeam requires classification value matching 1.*
Entity: ''IFCBEAM''
Requirements:
Classification: Pattern(''\w+''),Pattern(''1.*'')
```

### IfcColumn requires classification system Foobar

``` ids classification/column_system_foobar.ids
IfcColumn requires classification system Foobar
Entity: ''IFCCOLUMN''
Requirements:
Classification: ''Foobar''
```

### IfcColumn requires classification Foobar value 1

``` ids classification/column_system_foobar_value_1.ids
IfcColumn requires classification Foobar value 1
Entity: ''IFCCOLUMN''
Requirements:
Classification: ''Foobar'',''1''
```

### IfcColumn requires classification value matching 1.*

``` ids classification/column_value_pattern_1.ids
IfcColumn requires classification value matching 1.*
Entity: ''IFCCOLUMN''
Requirements:
Classification: Pattern(''\w+''),Pattern(''1.*'')
```

### IfcMaterial requires classification value 1

``` ids classification/material_any_system_value_1.ids
IfcMaterial requires classification value 1
IFC4 IFC4X3_ADD2
Entity: ''IFCMATERIAL''
Requirements:
Classification: Pattern(''\w+''),''1''
```

### IfcProject requires classification system Foobar

``` ids classification/project_system_foobar.ids
IfcProject requires classification system Foobar
Entity: ''IFCPROJECT''
Requirements:
Classification: ''Foobar''
```

### IfcSlab requires any classification

``` ids classification/slab_any_classification.ids
IfcSlab requires any classification
Entity: ''IFCSLAB''
Requirements:
Classification: Pattern(''\w+'')
```

### IfcSlab requires classification value 1

``` ids classification/slab_any_system_value_1.ids
IfcSlab requires classification value 1
Entity: ''IFCSLAB''
Requirements:
Classification: Pattern(''\w+''),''1''
```

### IfcSlab prohibits any classification

``` ids classification/slab_prohibited_any.ids
IfcSlab prohibits any classification
Entity: ''IFCSLAB''
Requirements:
Classification: Prohibited,Pattern(''\w+'')
```

### IfcSlab prohibits classification Foobar value 1

``` ids classification/slab_prohibited_foobar_1.ids
IfcSlab prohibits classification Foobar value 1
Entity: ''IFCSLAB''
Requirements:
Classification: Prohibited,''Foobar'',''1''
```

### IfcSlab requires classification system Foobar

``` ids classification/slab_system_foobar.ids
IfcSlab requires classification system Foobar
Entity: ''IFCSLAB''
Requirements:
Classification: ''Foobar''
```

### IfcSlab requires classification Foobar value 1

``` ids classification/slab_system_foobar_value_1.ids
IfcSlab requires classification Foobar value 1
Entity: ''IFCSLAB''
Requirements:
Classification: ''Foobar'',''1''
```

### IfcSlab requires classification system Foobar1

``` ids classification/slab_system_foobar1.ids
IfcSlab requires classification system Foobar1
Entity: ''IFCSLAB''
Requirements:
Classification: ''Foobar1''
```

### IfcSlab requires classification system matching Foo.*

``` ids classification/slab_system_pattern_foo.ids
IfcSlab requires classification system matching Foo.*
Entity: ''IFCSLAB''
Requirements:
Classification: Pattern(''Foo.*'')
```

### IfcSlab requires classification value matching 1.*

``` ids classification/slab_value_pattern_1.ids
IfcSlab requires classification value matching 1.*
Entity: ''IFCSLAB''
Requirements:
Classification: Pattern(''\w+''),Pattern(''1.*'')
```

### IfcWall requires any classification

``` ids classification/wall_any_classification.ids
IfcWall requires any classification
Entity: ''IFCWALL''
Requirements:
Classification: Pattern(''\w+'')
```

### IfcWall requires classification value 11

``` ids classification/wall_any_system_value_11.ids
IfcWall requires classification value 11
Entity: ''IFCWALL''
Requirements:
Classification: Pattern(''\w+''),''11''
```

### IfcWall requires classification value 22

``` ids classification/wall_any_system_value_22.ids
IfcWall requires classification value 22
Entity: ''IFCWALL''
Requirements:
Classification: Pattern(''\w+''),''22''
```

### IfcWall requires classification value X

``` ids classification/wall_any_system_value_x.ids
IfcWall requires classification value X
Entity: ''IFCWALL''
Requirements:
Classification: Pattern(''\w+''),''X''
```

### IfcWall optional classification value ExpectedValue

``` ids classification/wall_optional_value_expected.ids
IfcWall optional classification value ExpectedValue
Entity: ''IFCWALL''
Requirements:
Classification: Optional,Pattern(''\w+''),''ExpectedValue''
```

### IfcWall requires classification system Foobar

``` ids classification/wall_system_foobar.ids
IfcWall requires classification system Foobar
Entity: ''IFCWALL''
Requirements:
Classification: ''Foobar''
```

### IfcWall requires classification system matching Foo.*

``` ids classification/wall_system_pattern_foo.ids
IfcWall requires classification system matching Foo.*
Entity: ''IFCWALL''
Requirements:
Classification: Pattern(''Foo.*'')
```

## entity

### IfcBeam required in IfcWall/IfcSlab enumeration (invalid)

``` ids entity/beam_required_in_wall_slab_enumeration.ids
IfcBeam required in IfcWall/IfcSlab enumeration (invalid)
Entity: ''IFCBEAM''
Requirements:
Entity: Enumeration(''IFCWALL'',''IFCSLAB'')
```

### IFC2X3 IfcAirTerminal with DIFFUSER predefined type

``` ids entity/ifc2x3_airterminal_diffuser.ids
IFC2X3 IfcAirTerminal with DIFFUSER predefined type
IFC2X3
Entity: ''IFCAIRTERMINAL''
Requirements:
Entity: ''IFCAIRTERMINAL'',''DIFFUSER''
```

### IFC2X3 IfcAirTerminal with Name matching AIR-.*

``` ids entity/ifc2x3_airterminal_name_pattern.ids
IFC2X3 IfcAirTerminal with Name matching AIR-.*
IFC2X3
Entity: ''IFCAIRTERMINAL''
Requirements:
Attribute: ''Name'',Pattern(''AIR-.*'')
```

### IFC2X3 IfcAirTerminal existence via type mapping table

``` ids entity/ifc2x3_airterminal_required.ids
IFC2X3 IfcAirTerminal existence via type mapping table
IFC2X3
Entity: ''IFCAIRTERMINAL''
```

### IFC2X3 IfcAirTerminal with USERDEFINED predefined type

``` ids entity/ifc2x3_airterminal_userdefined.ids
IFC2X3 IfcAirTerminal with USERDEFINED predefined type
IFC2X3
Entity: ''IFCAIRTERMINAL''
Requirements:
Entity: ''IFCAIRTERMINAL'',''USERDEFINED''
```

### Non-existent entity IFCRABBIT (invalid)

``` ids entity/nonexistent_entity_ifcrabbit.ids
Non-existent entity IFCRABBIT (invalid)
Entity: ''IFCWALL''
Requirements:
Entity: ''IFCRABBIT''
```

### IfcSlab in IfcWall/IfcSlab enumeration

``` ids entity/slab_in_wall_slab_enumeration.ids
IfcSlab in IfcWall/IfcSlab enumeration
Entity: ''IFCSLAB''
Requirements:
Entity: Enumeration(''IFCWALL'',''IFCSLAB'')
```

### IfcSlab required to be IfcWall (invalid)

``` ids entity/slab_required_to_be_wall.ids
IfcSlab required to be IfcWall (invalid)
Entity: ''IFCSLAB''
Requirements:
Entity: ''IFCWALL''
```

### IfcTaskType with user-defined predefined type TASKY

``` ids entity/tasktype_predefined_type_tasky.ids
IfcTaskType with user-defined predefined type TASKY
IFC4 IFC4X3_ADD2
Entity: ''IFCTASKTYPE''
Requirements:
Entity: ''IFCTASKTYPE'',''TASKY''
```

### IfcWall in IfcWall/IfcSlab enumeration

``` ids entity/wall_in_wall_slab_enumeration.ids
IfcWall in IfcWall/IfcSlab enumeration
Entity: ''IFCWALL''
Requirements:
Entity: Enumeration(''IFCWALL'',''IFCSLAB'')
```

### IfcWall matches IfcWall

``` ids entity/wall_matches_wall.ids
IfcWall matches IfcWall
Entity: ''IFCWALL''
Requirements:
Entity: ''IFCWALL''
```

### Mixed-case entity name IfcWall (invalid)

``` ids entity/wall_mixed_case_entity_name.ids
Mixed-case entity name IfcWall (invalid)
Entity: ''IFCWALL''
Requirements:
Entity: ''IfcWall''
```

### IfcWall with lowercase predefined type solidwall

``` ids entity/wall_predefined_type_lowercase_solidwall.ids
IfcWall with lowercase predefined type solidwall
IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Entity: ''IFCWALL'',''solidwall''
```

### IfcWall predefined type matching FOO.*

``` ids entity/wall_predefined_type_pattern_foo.ids
IfcWall predefined type matching FOO.*
IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Entity: ''IFCWALL'',Pattern(''FOO.*'')
```

### IfcWall with SOLIDWALL predefined type

``` ids entity/wall_predefined_type_solidwall.ids
IfcWall with SOLIDWALL predefined type
IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Entity: ''IFCWALL'',''SOLIDWALL''
```

### IfcWall with user-defined predefined type WALDO

``` ids entity/wall_predefined_type_waldo.ids
IfcWall with user-defined predefined type WALDO
IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Entity: ''IFCWALL'',''WALDO''
```

### IfcWall with predefined type X

``` ids entity/wall_predefined_type_x.ids
IfcWall with predefined type X
IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Entity: ''IFCWALL'',''X''
```

### IfcWall required to match IFC.*TYPE pattern (invalid)

``` ids entity/wall_required_to_match_type_pattern.ids
IfcWall required to match IFC.*TYPE pattern (invalid)
Entity: ''IFCWALL''
Requirements:
Entity: Pattern(''IFC.*TYPE'')
```

### IfcWallStandardCase required to be IfcWall (invalid)

``` ids entity/wallstandardcase_required_to_be_wall.ids
IfcWallStandardCase required to be IfcWall (invalid)
Entity: ''IFCWALLSTANDARDCASE''
Requirements:
Entity: ''IFCWALL''
```

### IfcWallType matches IFC.*TYPE pattern

``` ids entity/walltype_matches_type_pattern.ids
IfcWallType matches IFC.*TYPE pattern
Entity: ''IFCWALLTYPE''
Requirements:
Entity: Pattern(''IFC.*TYPE'')
```

### IfcWallType with USERDEFINED predefined type

``` ids entity/walltype_predefined_type_userdefined.ids
IfcWallType with USERDEFINED predefined type
Entity: ''IFCWALLTYPE''
Requirements:
Entity: ''IFCWALLTYPE'',''USERDEFINED''
```

### IfcWallType with user-defined predefined type WALDO

``` ids entity/walltype_predefined_type_waldo.ids
IfcWallType with user-defined predefined type WALDO
Entity: ''IFCWALLTYPE''
Requirements:
Entity: ''IFCWALLTYPE'',''WALDO''
```

## ids

### Optional IfcWall Name equals Waldo (IFC4)

``` ids ids/minimal_optional_wall_name_waldo_ifc4.ids
Optional IfcWall Name equals Waldo (IFC4)
IFC4 IFC4X3_ADD2
Optional
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',''Waldo''
```

### Optional IfcWall requires both Name and Description

``` ids ids/optional_wall_name_and_description.ids
Optional IfcWall requires both Name and Description
Optional
IFC2X3
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',''Waldo''
Attribute: ''Description'',''Foobar''
```

### Optional IfcWall Name equals Waldo (IFC2X3)

``` ids ids/optional_wall_name_waldo_ifc2x3.ids
Optional IfcWall Name equals Waldo (IFC2X3)
Optional
IFC2X3
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',''Waldo''
```

### Optional IfcWall with required Name and optional Description

``` ids ids/optional_wall_required_name_optional_description.ids
Optional IfcWall with required Name and optional Description
Optional
IFC2X3
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',''Waldo''
Attribute: Optional,''Description'',''Foobar''
```

### Prohibited IfcWall specification

``` ids ids/prohibited_wall.ids
Prohibited IfcWall specification
Prohibited
IFC2X3
Entity: ''IFCWALL''
```

### Prohibited IfcWall specification with requirements (invalid)

``` ids ids/prohibited_wall_with_requirements.ids
Prohibited IfcWall specification with requirements (invalid)
Prohibited
IFC2X3
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',''Waldo''
```

### Prohibited IfcWindow specification

``` ids ids/prohibited_window.ids
Prohibited IfcWindow specification
Prohibited
IFC2X3
Entity: ''IFCWINDOW''
```

### Required IfcWall Name equals Waldo

``` ids ids/required_wall_name_waldo.ids
Required IfcWall Name equals Waldo
IFC2X3
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',''Waldo''
```

## material

### IfcWall requires any material

``` ids material/wall_any_material.ids
IfcWall requires any material
Entity: ''IFCWALL''
Requirements:
Material: 
```

### IfcWall requires material Bar

``` ids material/wall_material_bar.ids
IfcWall requires material Bar
Entity: ''IFCWALL''
Requirements:
Material: ''Bar''
```

### IfcWall requires material Foo

``` ids material/wall_material_foo.ids
IfcWall requires material Foo
Entity: ''IFCWALL''
Requirements:
Material: ''Foo''
```

### IfcWall optional material Foo

``` ids material/wall_optional_material_foo.ids
IfcWall optional material Foo
Entity: ''IFCWALL''
Requirements:
Material: Optional,''Foo''
```

### IfcWall prohibits any material

``` ids material/wall_prohibited_material.ids
IfcWall prohibits any material
Entity: ''IFCWALL''
Requirements:
Material: Prohibited,
```

## partof

### IfcElementAssembly aggregated in any entity

``` ids partof/assembly_aggregated_in_any.ids
IfcElementAssembly aggregated in any entity
Entity: ''IFCELEMENTASSEMBLY''
Requirements:
PartOf: Pattern(''.*''),IFCRELAGGREGATES
```

### IfcElementAssembly contained in any spatial structure

``` ids partof/assembly_contained_in_any.ids
IfcElementAssembly contained in any spatial structure
Entity: ''IFCELEMENTASSEMBLY''
Requirements:
PartOf: Pattern(''.*''),IFCRELCONTAINEDINSPATIALSTRUCTURE
```

### IfcElementAssembly contained in IfcSite

``` ids partof/assembly_contained_in_site.ids
IfcElementAssembly contained in IfcSite
Entity: ''IFCELEMENTASSEMBLY''
Requirements:
PartOf: ''IFCSITE'',IFCRELCONTAINEDINSPATIALSTRUCTURE
```

### IfcElementAssembly contained in IfcSpace

``` ids partof/assembly_contained_in_space.ids
IfcElementAssembly contained in IfcSpace
Entity: ''IFCELEMENTASSEMBLY''
Requirements:
PartOf: ''IFCSPACE'',IFCRELCONTAINEDINSPATIALSTRUCTURE
```

### IfcElementAssembly contained in IfcSpace predefined type BURROW

``` ids partof/assembly_contained_in_space_burrow.ids
IfcElementAssembly contained in IfcSpace predefined type BURROW
IFC4 IFC4X3_ADD2
Entity: ''IFCELEMENTASSEMBLY''
Requirements:
PartOf: ''IFCSPACE'',''BURROW'',IFCRELCONTAINEDINSPATIALSTRUCTURE
```

### IfcElementAssembly contained in IfcSpace predefined type WARREN

``` ids partof/assembly_contained_in_space_warren.ids
IfcElementAssembly contained in IfcSpace predefined type WARREN
IFC4 IFC4X3_ADD2
Entity: ''IFCELEMENTASSEMBLY''
Requirements:
PartOf: ''IFCSPACE'',''WARREN'',IFCRELCONTAINEDINSPATIALSTRUCTURE
```

### IfcElementAssembly grouped in any entity

``` ids partof/assembly_grouped_in_any.ids
IfcElementAssembly grouped in any entity
Entity: ''IFCELEMENTASSEMBLY''
Requirements:
PartOf: Pattern(''.*''),IFCRELASSIGNSTOGROUP
```

### IfcElementAssembly grouped in IfcGroup

``` ids partof/assembly_grouped_in_ifcgroup.ids
IfcElementAssembly grouped in IfcGroup
Entity: ''IFCELEMENTASSEMBLY''
Requirements:
PartOf: ''IFCGROUP'',IFCRELASSIGNSTOGROUP
```

### IfcElementAssembly grouped in IfcInventory

``` ids partof/assembly_grouped_in_inventory.ids
IfcElementAssembly grouped in IfcInventory
Entity: ''IFCELEMENTASSEMBLY''
Requirements:
PartOf: ''IFCINVENTORY'',IFCRELASSIGNSTOGROUP
```

### IfcElementAssembly grouped in IfcInventory predefined type BUNNARY (invalid)

``` ids partof/assembly_grouped_in_inventory_bunnary.ids
IfcElementAssembly grouped in IfcInventory predefined type BUNNARY (invalid)
Entity: ''IFCELEMENTASSEMBLY''
Requirements:
PartOf: ''IFCINVENTORY'',''BUNNARY'',IFCRELASSIGNSTOGROUP
```

### IfcElementAssembly grouped in IfcInventory predefined type BUNNY

``` ids partof/assembly_grouped_in_inventory_bunny.ids
IfcElementAssembly grouped in IfcInventory predefined type BUNNY
IFC4 IFC4X3_ADD2
Entity: ''IFCELEMENTASSEMBLY''
Requirements:
PartOf: ''IFCINVENTORY'',''BUNNY'',IFCRELASSIGNSTOGROUP
```

### IfcBeam aggregated in IfcElementAssembly

``` ids partof/beam_aggregated_in_assembly.ids
IfcBeam aggregated in IfcElementAssembly
Entity: ''IFCBEAM''
Requirements:
PartOf: ''IFCELEMENTASSEMBLY'',IFCRELAGGREGATES
```

### IfcBeam aggregated in IfcBuilding

``` ids partof/beam_aggregated_in_building.ids
IfcBeam aggregated in IfcBuilding
Entity: ''IFCBEAM''
Requirements:
PartOf: ''IFCBUILDING'',IFCRELAGGREGATES
```

### IfcBeam aggregated in IfcSlab

``` ids partof/beam_aggregated_in_slab.ids
IfcBeam aggregated in IfcSlab
Entity: ''IFCBEAM''
Requirements:
PartOf: ''IFCSLAB'',IFCRELAGGREGATES
```

### IfcBeam aggregated in IfcSlab predefined type BASESLAB

``` ids partof/beam_aggregated_in_slab_baseslab.ids
IfcBeam aggregated in IfcSlab predefined type BASESLAB
Entity: ''IFCBEAM''
Requirements:
PartOf: ''IFCSLAB'',''BASESLAB'',IFCRELAGGREGATES
```

### IfcBeam aggregated in IfcSlab predefined type SLABRADOR

``` ids partof/beam_aggregated_in_slab_slabrador.ids
IfcBeam aggregated in IfcSlab predefined type SLABRADOR
Entity: ''IFCBEAM''
Requirements:
PartOf: ''IFCSLAB'',''SLABRADOR'',IFCRELAGGREGATES
```

### IfcBeam aggregated in IfcWall

``` ids partof/beam_aggregated_in_wall.ids
IfcBeam aggregated in IfcWall
Entity: ''IFCBEAM''
Requirements:
PartOf: ''IFCWALL'',IFCRELAGGREGATES
```

### IfcBeam contained in IfcSpace

``` ids partof/beam_contained_in_space.ids
IfcBeam contained in IfcSpace
Entity: ''IFCBEAM''
Requirements:
PartOf: ''IFCSPACE'',IFCRELCONTAINEDINSPATIALSTRUCTURE
```

### IfcDiscreteAccessory nested in any entity

``` ids partof/discrete_accessory_nested_in_any.ids
IfcDiscreteAccessory nested in any entity
Entity: ''IFCDISCRETEACCESSORY''
Requirements:
PartOf: Pattern(''.*''),IFCRELNESTS
```

### IfcDiscreteAccessory nested in IfcBeam

``` ids partof/discrete_accessory_nested_in_beam.ids
IfcDiscreteAccessory nested in IfcBeam
Entity: ''IFCDISCRETEACCESSORY''
Requirements:
PartOf: ''IFCBEAM'',IFCRELNESTS
```

### IfcDiscreteAccessory nested in IfcFurniture

``` ids partof/discrete_accessory_nested_in_furniture.ids
IfcDiscreteAccessory nested in IfcFurniture
IFC4 IFC4X3_ADD2
Entity: ''IFCDISCRETEACCESSORY''
Requirements:
PartOf: ''IFCFURNITURE'',IFCRELNESTS
```

### IfcDiscreteAccessory nested in IfcFurniture predefined type LITTERBOX

``` ids partof/discrete_accessory_nested_in_furniture_litterbox.ids
IfcDiscreteAccessory nested in IfcFurniture predefined type LITTERBOX
IFC4 IFC4X3_ADD2
Entity: ''IFCDISCRETEACCESSORY''
Requirements:
PartOf: ''IFCFURNITURE'',''LITTERBOX'',IFCRELNESTS
```

### IfcDiscreteAccessory nested in IfcFurniture predefined type WATERBOTTLE

``` ids partof/discrete_accessory_nested_in_furniture_waterbottle.ids
IfcDiscreteAccessory nested in IfcFurniture predefined type WATERBOTTLE
IFC4 IFC4X3_ADD2
Entity: ''IFCDISCRETEACCESSORY''
Requirements:
PartOf: ''IFCFURNITURE'',''WATERBOTTLE'',IFCRELNESTS
```

### IfcFurniture nested in any entity

``` ids partof/furniture_nested_in_any.ids
IfcFurniture nested in any entity
IFC4 IFC4X3_ADD2
Entity: ''IFCFURNITURE''
Requirements:
PartOf: Pattern(''.*''),IFCRELNESTS
```

### IfcMechanicalFastener nested in IfcFurniture

``` ids partof/mechanical_fastener_nested_in_furniture.ids
IfcMechanicalFastener nested in IfcFurniture
IFC4 IFC4X3_ADD2
Entity: ''IFCMECHANICALFASTENER''
Requirements:
PartOf: ''IFCFURNITURE'',IFCRELNESTS
```

### IfcSpace contained in any spatial structure

``` ids partof/space_contained_in_any.ids
IfcSpace contained in any spatial structure
Entity: ''IFCSPACE''
Requirements:
PartOf: Pattern(''.*''),IFCRELCONTAINEDINSPATIALSTRUCTURE
```

### IfcWall aggregated in any entity

``` ids partof/wall_aggregated_in_any.ids
IfcWall aggregated in any entity
Entity: ''IFCWALL''
Requirements:
PartOf: Pattern(''.*''),IFCRELAGGREGATES
```

### IfcWall prohibits aggregation

``` ids partof/wall_prohibited_aggregate.ids
IfcWall prohibits aggregation
Entity: ''IFCWALL''
Requirements:
PartOf: Prohibited,Pattern(''.*''),IFCRELAGGREGATES
```

## property

### IfcDoor PanelOperation equals SWINGING

``` ids property/door_panel_operation_swinging.ids
IfcDoor PanelOperation equals SWINGING
Entity: ''IFCDOOR''
Requirements:
Property: ''Foo_Bar'',''PanelOperation'',IFCDOORPANELOPERATIONENUM,''SWINGING''
```

### IfcDoor PanelOperation equals SWONGING

``` ids property/door_panel_operation_swonging.ids
IfcDoor PanelOperation equals SWONGING
Entity: ''IFCDOOR''
Requirements:
Property: ''Foo_Bar'',''PanelOperation'',IFCDOORPANELOPERATIONENUM,''SWONGING''
```

### IfcMaterial requires Custom_Pset Foo (IFC2X3)

``` ids property/material_custom_pset_foo_ifc2x3.ids
IfcMaterial requires Custom_Pset Foo (IFC2X3)
IFC2X3
Entity: ''IFCMATERIAL''
Requirements:
Property: ''Custom_Pset'',''Foo'',IFCLABEL
```

### IfcMaterial requires Custom_Pset Foo (IFC4)

``` ids property/material_custom_pset_foo_ifc4.ids
IfcMaterial requires Custom_Pset Foo (IFC4)
IFC4 IFC4X3_ADD2
Entity: ''IFCMATERIAL''
Requirements:
Property: ''Custom_Pset'',''Foo'',IFCLABEL
```

### IfcProject requires Custom_Pset Foo (IFC2X3)

``` ids property/project_custom_pset_foo_ifc2x3.ids
IfcProject requires Custom_Pset Foo (IFC2X3)
IFC2X3
Entity: ''IFCPROJECT''
Requirements:
Property: ''Custom_Pset'',''Foo'',IFCLABEL
```

### IfcProject requires Custom_Pset Foo (IFC4)

``` ids property/project_custom_pset_foo_ifc4.ids
IfcProject requires Custom_Pset Foo (IFC4)
IFC4 IFC4X3_ADD2
Entity: ''IFCPROJECT''
Requirements:
Property: ''Custom_Pset'',''Foo'',IFCLABEL
```

### IfcWall requires IFCAREAMEASURE property Foo

``` ids property/wall_area_measure_foo.ids
IfcWall requires IFCAREAMEASURE property Foo
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCAREAMEASURE
```

### IfcWall requires IFCBOOLEAN property Foo

``` ids property/wall_boolean_foo.ids
IfcWall requires IFCBOOLEAN property Foo
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCBOOLEAN
```

### IfcWall requires IFCBOOLEAN property Foo equals false

``` ids property/wall_boolean_foo_false.ids
IfcWall requires IFCBOOLEAN property Foo equals false
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCBOOLEAN,''false''
```

### IfcWall requires IFCBOOLEAN property Foo equals true

``` ids property/wall_boolean_foo_true.ids
IfcWall requires IFCBOOLEAN property Foo equals true
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCBOOLEAN,''true''
```

### IfcWall IFCBOOLEAN property Foo with uppercase FALSE (invalid)

``` ids property/wall_boolean_foo_uppercase_false.ids
IfcWall IFCBOOLEAN property Foo with uppercase FALSE (invalid)
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCBOOLEAN,''FALSE''
```

### IfcWall Pset_WallCommon Status equals DEMOLISH

``` ids property/wall_common_status_demolish.ids
IfcWall Pset_WallCommon Status equals DEMOLISH
IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Property: ''Pset_WallCommon'',''Status'',IFCLABEL,''DEMOLISH''
```

### IfcWall Pset_WallCommon Status equals EXISTING

``` ids property/wall_common_status_existing.ids
IfcWall Pset_WallCommon Status equals EXISTING
IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Property: ''Pset_WallCommon'',''Status'',IFCLABEL,''EXISTING''
```

### IfcWall Pset_WallCommon Status equals NEW

``` ids property/wall_common_status_new.ids
IfcWall Pset_WallCommon Status equals NEW
IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Property: ''Pset_WallCommon'',''Status'',IFCLABEL,''NEW''
```

### IfcWall requires IFCDATE property Foo equals 2022-01-01

``` ids property/wall_date_foo_2022_01_01.ids
IfcWall requires IFCDATE property Foo equals 2022-01-01
IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCDATE,''2022-01-01''
```

### IfcWall requires IFCDURATION property Foo

``` ids property/wall_duration_foo.ids
IfcWall requires IFCDURATION property Foo
IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCDURATION
```

### IfcWall requires IFCDURATION property Foo equals PT16H

``` ids property/wall_duration_foo_pt16h.ids
IfcWall requires IFCDURATION property Foo equals PT16H
IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCDURATION,''PT16H''
```

### IfcWall IFCIDENTIFIER property exceeding 255 characters

``` ids property/wall_identifier_over_255_chars.ids
IfcWall IFCIDENTIFIER property exceeding 255 characters
IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCIDENTIFIER,''123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345_extra_characters''
```

### IfcWall requires IFCINTEGER property Foo equals 42

``` ids property/wall_integer_foo_42.ids
IfcWall requires IFCINTEGER property Foo equals 42
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCINTEGER,''42''
```

### IfcWall IFCINTEGER property Foo with decimal 42.0 (invalid)

``` ids property/wall_integer_foo_42_0.ids
IfcWall IFCINTEGER property Foo with decimal 42.0 (invalid)
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCINTEGER,''42.0''
```

### IfcWall IFCINTEGER property Foo with trailing dot 42. (invalid)

``` ids property/wall_integer_foo_42_dot.ids
IfcWall IFCINTEGER property Foo with trailing dot 42. (invalid)
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCINTEGER,''42.''
```

### IfcWall IFCINTEGER property Foo with float 42.3 (invalid)

``` ids property/wall_integer_foo_float_42_3.ids
IfcWall IFCINTEGER property Foo with float 42.3 (invalid)
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCINTEGER,''42.3''
```

### IfcWall requires IFCLABEL property Foo

``` ids property/wall_label_foo.ids
IfcWall requires IFCLABEL property Foo
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLABEL
```

### IfcWall requires IFCLABEL property Foo equals 1

``` ids property/wall_label_foo_equals_1.ids
IfcWall requires IFCLABEL property Foo equals 1
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLABEL,''1''
```

### IfcWall requires IFCLABEL property Foo equals Bar

``` ids property/wall_label_foo_equals_bar.ids
IfcWall requires IFCLABEL property Foo equals Bar
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLABEL,''Bar''
```

### IfcWall requires IFCLABEL property Foo equals X

``` ids property/wall_label_foo_equals_x.ids
IfcWall requires IFCLABEL property Foo equals X
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLABEL,''X''
```

### IfcWall requires IFCLABEL property Foo equals Y

``` ids property/wall_label_foo_equals_y.ids
IfcWall requires IFCLABEL property Foo equals Y
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLABEL,''Y''
```

### IfcWall requires IFCLABEL property Foo equals Z

``` ids property/wall_label_foo_equals_z.ids
IfcWall requires IFCLABEL property Foo equals Z
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLABEL,''Z''
```

### IfcWall IFCLABEL property with non-ASCII characters

``` ids property/wall_label_non_ascii.ids
IfcWall IFCLABEL property with non-ASCII characters
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLABEL,''♫Don'tÄrgerhôtelЊет''
```

### IfcWall requires IFCLENGTHMEASURE property Foo

``` ids property/wall_length_foo.ids
IfcWall requires IFCLENGTHMEASURE property Foo
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLENGTHMEASURE
```

### IfcWall requires IFCLENGTHMEASURE property Foo equals 1

``` ids property/wall_length_foo_equals_1.ids
IfcWall requires IFCLENGTHMEASURE property Foo equals 1
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLENGTHMEASURE,''1''
```

### IfcWall requires IFCLENGTHMEASURE property Foo equals 2

``` ids property/wall_length_foo_equals_2.ids
IfcWall requires IFCLENGTHMEASURE property Foo equals 2
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLENGTHMEASURE,''2''
```

### IfcWall requires IFCLENGTHMEASURE property Foo equals 3

``` ids property/wall_length_foo_equals_3.ids
IfcWall requires IFCLENGTHMEASURE property Foo equals 3
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLENGTHMEASURE,''3''
```

### IfcWall requires IFCLENGTHMEASURE property Foo equals 5

``` ids property/wall_length_foo_equals_5.ids
IfcWall requires IFCLENGTHMEASURE property Foo equals 5
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLENGTHMEASURE,''5''
```

### IfcWall requires IFCLENGTHMEASURE property MyLength in Foo

``` ids property/wall_length_pset_foo_mylength.ids
IfcWall requires IFCLENGTHMEASURE property MyLength in Foo
Entity: ''IFCWALL''
Requirements:
Property: ''Foo'',''MyLength'',IFCLENGTHMEASURE
```

### IfcWall requires IFCLOGICAL property Foo

``` ids property/wall_logical_foo.ids
IfcWall requires IFCLOGICAL property Foo
IFC4 IFC4X3_ADD2
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLOGICAL
```

### IfcWall optional IFCLABEL property Bar

``` ids property/wall_optional_label_bar.ids
IfcWall optional IFCLABEL property Bar
Entity: ''IFCWALL''
Requirements:
Property: Optional,''Foo_Bar'',''Bar'',IFCLABEL
```

### IfcWall optional IFCLABEL property Foo

``` ids property/wall_optional_label_foo.ids
IfcWall optional IFCLABEL property Foo
Entity: ''IFCWALL''
Requirements:
Property: Optional,''Foo_Bar'',''Foo'',IFCLABEL
```

### IfcWall prohibits property Foo in Foo_Bar

``` ids property/wall_prohibited_foo.ids
IfcWall prohibits property Foo in Foo_Bar
Entity: ''IFCWALL''
Requirements:
Property: Prohibited,''Foo_Bar'',''Foo''
```

### IfcWall properties matching Foo.* in enumeration x or y

``` ids property/wall_property_pattern_foo_enum_x_y.ids
IfcWall properties matching Foo.* in enumeration x or y
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',Pattern(''Foo.*''),IFCLABEL,Enumeration(''x'',''y'')
```

### IfcWall properties matching Foo.* equal x

``` ids property/wall_property_pattern_foo_equals_x.ids
IfcWall properties matching Foo.* equal x
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',Pattern(''Foo.*''),IFCLABEL,''x''
```

### IfcWall property sets matching Foo_.* require IFCLABEL Foo

``` ids property/wall_pset_pattern_foo_label.ids
IfcWall property sets matching Foo_.* require IFCLABEL Foo
Entity: ''IFCWALL''
Requirements:
Property: Pattern(''Foo_.*''),''Foo'',IFCLABEL
```

### IfcWall requires IFCREAL property Foo equals 42

``` ids property/wall_real_foo_42.ids
IfcWall requires IFCREAL property Foo equals 42
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''42''
```

### IfcWall requires IFCREAL property Foo equals 42.0

``` ids property/wall_real_foo_42_0.ids
IfcWall requires IFCREAL property Foo equals 42.0
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''42.0''
```

### IfcWall requires IFCREAL property Foo equals 42.3

``` ids property/wall_real_foo_42_3.ids
IfcWall requires IFCREAL property Foo equals 42.3
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''42.3''
```

### IfcWall IFCREAL property Foo with comma decimal 42,3 (invalid)

``` ids property/wall_real_foo_comma_decimal.ids
IfcWall IFCREAL property Foo with comma decimal 42,3 (invalid)
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''42,3''
```

### IfcWall IFCREAL property Foo with thousands separator 123,4.5 (invalid)

``` ids property/wall_real_foo_thousands_separator.ids
IfcWall IFCREAL property Foo with thousands separator 123,4.5 (invalid)
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''123,4.5''
```

### IfcWall IFCREAL property in scientific notation 1.2345e3

``` ids property/wall_real_scientific_lowercase_e.ids
IfcWall IFCREAL property in scientific notation 1.2345e3
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''1.2345e3''
```

### IfcWall IFCREAL property in scientific notation 1.2345E3

``` ids property/wall_real_scientific_uppercase_e.ids
IfcWall IFCREAL property in scientific notation 1.2345E3
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''1.2345E3''
```

### IfcWall requires IFCTIMEMEASURE property Foo equals 2

``` ids property/wall_time_measure_foo_equals_2.ids
IfcWall requires IFCTIMEMEASURE property Foo equals 2
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCTIMEMEASURE,''2''
```

### IfcWallType requires IFCLABEL property Foo

``` ids property/walltype_label_foo.ids
IfcWallType requires IFCLABEL property Foo
Entity: ''IFCWALLTYPE''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLABEL
```

### IfcWallType requires IFCLABEL property Foo equals Bar

``` ids property/walltype_label_foo_equals_bar.ids
IfcWallType requires IFCLABEL property Foo equals Bar
Entity: ''IFCWALLTYPE''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCLABEL,''Bar''
```

### Optional IfcWallType Pset_WallCommon FireRating pattern

``` ids property/walltype_optional_fire_rating_pattern.ids
Optional IfcWallType Pset_WallCommon FireRating pattern
Optional
IFC4 IFC4X3_ADD2
Entity: ''IFCWALLTYPE''
Requirements:
Property: ''Pset_WallCommon'',''FireRating'',IFCLABEL,Pattern(''(-|[0-9]{2,3})\/(-|[0-9]{2,3})\/(-|[0-9]{2,3})'')
```

## restriction

### Exclusive numeric bounds between 0 and 10

``` ids restriction/bounds_exclusive_0_to_10.ids
Exclusive numeric bounds between 0 and 10
Entity: ''IFCSURFACESTYLEREFRACTION''
Requirements:
Attribute: ''RefractionIndex'',xs:double MinExclusive(''0'') MaxExclusive(''10'')
```

### Inclusive numeric bounds between 0 and 10

``` ids restriction/bounds_inclusive_0_to_10.ids
Inclusive numeric bounds between 0 and 10
Entity: ''IFCSURFACESTYLEREFRACTION''
Requirements:
Attribute: ''RefractionIndex'',xs:double MinInclusive(''0'') MaxInclusive(''10'')
```

### String length restriction equals 2

``` ids restriction/length_equals_2.ids
String length restriction equals 2
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',Length(''2'')
```

### String length restriction between 2 and 3

``` ids restriction/length_min_2_max_3.ids
String length restriction between 2 and 3
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',MinLength(''2'') MaxLength(''3'')
```

### Optional regex pattern on numeric attribute (invalid)

``` ids restriction/optional_pattern_on_number.ids
Optional regex pattern on numeric attribute (invalid)
Optional
Entity: ''IFCSURFACESTYLEREFRACTION''
Requirements:
Attribute: ''RefractionIndex'',Pattern(''.*'')
```

### Regex pattern on numeric attribute (invalid)

``` ids restriction/pattern_on_number.ids
Regex pattern on numeric attribute (invalid)
Entity: ''IFCSURFACESTYLEREFRACTION''
Requirements:
Attribute: ''RefractionIndex'',Pattern(''.*'')
```

### Regex OR patterns [a-z]{2}[0-9]{2} or [A-Z]{2}[0-9]{2}

``` ids restriction/pattern_or_lower_then_upper.ids
Regex OR patterns [a-z]{2}[0-9]{2} or [A-Z]{2}[0-9]{2}
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',Pattern(''[a-z]{2}[0-9]{2}'') Pattern(''[A-Z]{2}[0-9]{2}'')
```

### Regex OR patterns [a-z]{3}[0-9]{2} or [A-Z]{3}[0-9]{2}

``` ids restriction/pattern_or_three_letters_two_digits.ids
Regex OR patterns [a-z]{3}[0-9]{2} or [A-Z]{3}[0-9]{2}
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',Pattern(''[a-z]{3}[0-9]{2}'') Pattern(''[A-Z]{3}[0-9]{2}'')
```

### Regex OR patterns [A-Z]{2}[0-9]{2} or [a-z]{2}[0-9]{2}

``` ids restriction/pattern_or_upper_then_lower.ids
Regex OR patterns [A-Z]{2}[0-9]{2} or [a-z]{2}[0-9]{2}
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',Pattern(''[A-Z]{2}[0-9]{2}'') Pattern(''[a-z]{2}[0-9]{2}'')
```

### Regex pattern [A-Z]{2}[0-9]{2}

``` ids restriction/pattern_two_upper_two_digits.ids
Regex pattern [A-Z]{2}[0-9]{2}
Entity: ''IFCWALL''
Requirements:
Attribute: ''Name'',Pattern(''[A-Z]{2}[0-9]{2}'')
```

## tolerance

### Floating point comparison tolerance for -1000000

``` ids tolerance/floating_point_negative_high_number.ids
Floating point comparison tolerance for -1000000
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''-1000000.''
```

### Floating point comparison tolerance for -0.0000001

``` ids tolerance/floating_point_negative_low_number.ids
Floating point comparison tolerance for -0.0000001
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''-0.0000001''
```

### Floating point comparison tolerance for -1

``` ids tolerance/floating_point_negative_one.ids
Floating point comparison tolerance for -1
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''-1.''
```

### Floating point comparison tolerance for 1

``` ids tolerance/floating_point_one.ids
Floating point comparison tolerance for 1
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''1.''
```

### Floating point comparison tolerance for 100000

``` ids tolerance/floating_point_positive_high_number.ids
Floating point comparison tolerance for 100000
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''100000.''
```

### Floating point comparison tolerance for 0.0000001

``` ids tolerance/floating_point_positive_low_number.ids
Floating point comparison tolerance for 0.0000001
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''0.0000001''
```

### Floating point range > 0 (exclusive)

``` ids tolerance/floating_point_range_greater_than_zero_exclusive.ids
Floating point range > 0 (exclusive)
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,xs:double MinExclusive(''0.'')
```

### Floating point range >= 0 (inclusive)

``` ids tolerance/floating_point_range_greater_than_zero_inclusive.ids
Floating point range >= 0 (inclusive)
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,xs:double MinInclusive(''0.'')
```

### Floating point range < 0 (exclusive)

``` ids tolerance/floating_point_range_lower_than_zero_exclusive.ids
Floating point range < 0 (exclusive)
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,xs:double MaxExclusive(''0.'')
```

### Floating point range <= 0 (inclusive)

``` ids tolerance/floating_point_range_lower_than_zero_inclusive.ids
Floating point range <= 0 (inclusive)
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,xs:double MaxInclusive(''0.'')
```

### Floating point comparison tolerance for 0

``` ids tolerance/floating_point_zero.ids
Floating point comparison tolerance for 0
Entity: ''IFCWALL''
Requirements:
Property: ''Foo_Bar'',''Foo'',IFCREAL,''0.''
```

