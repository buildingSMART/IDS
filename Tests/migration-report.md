# Manual vs. Generated IFC Matching Entities Report

Compares domain entities from commit `753845b` (manual) against the matching entities in the generated `.ifc` file for the same schema version, with pre-conversion full file paths from `fd567a3`.

---
## Theme: `attribute`

### `attribute/cartesian_point_origin` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/invalid-derived_attributes_cannot_be_checked_and_always_fail.ifc`
```step
/* ORIGINAL */
#1=IFCCARTESIANPOINT((0.,0.,0.));
/* GENERATED */
#13=IFCCARTESIANPOINT((0.,0.,0.));
```

### `attribute/classification_date_2022_01_01` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-dates_are_treated_as_strings_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCCLASSIFICATION($,$,'2022-01-01','Name',$,$,$);
/* GENERATED */
#13=IFCCLASSIFICATION($,$,'2022-01-01','Name',$,$,$);
```

### `attribute/classification_date_with_tz` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/fail-dates_are_treated_as_strings_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCCLASSIFICATION($,$,'2022-01-01+00:00','Name',$,$,$);
/* GENERATED */
#13=IFCCLASSIFICATION($,$,'2022-01-01+00:00','Name',$,$,$);
```

### `attribute/material_layer_set_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-name_restrictions_will_match_any_result_1_3.ifc`
```step
/* ORIGINAL */
#1=IFCMATERIALLAYER($,1.,$,$,$,$,$);
#2=IFCMATERIALLAYERSET((#1),'Foo',$);
/* GENERATED */
#13=IFCMATERIALLAYERSET((#14),'Foo',$);
#14=IFCMATERIALLAYER($,1.,$,$,$,$,$);
```

### `attribute/person_and_organization` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/invalid-inverse_attributes_cannot_be_checked_and_always_fail.ifc`
```step
/* ORIGINAL */
#1=IFCPERSON($,$,$,$,$,$,$,$);
#2=IFCORGANIZATION($,'Foo',$,$,$);
#3=IFCPERSONANDORGANIZATION(#1,#2,$);
/* GENERATED */
#13=IFCPERSON($,$,$,$,$,$,$,$);
#14=IFCORGANIZATION($,'Foo',$,$,$);
#15=IFCPERSONANDORGANIZATION(#13,#14,$);
```

### `attribute/person_id_255_chars` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/fail-ids_does_not_handle_string_truncation_such_as_for_identifiers.ifc`
```step
/* ORIGINAL */
#1=IFCPERSON('123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345',$,$,$,$,$,$,$);
/* GENERATED */
#13=IFCPERSON('123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345',$,$,$,$,$,$,$);
```

### `attribute/presentation_layer_empty_styles` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/fail-attributes_with_an_empty_set_always_fail.ifc`
```step
/* ORIGINAL */
#1=IFCCARTESIANPOINT((0.,0.,0.));
#2=IFCPRESENTATIONLAYERWITHSTYLE('Foo',$,(#1),$,.T.,.F.,.F.,());
/* GENERATED */
#13=IFCCARTESIANPOINT((0.,0.,0.));
#14=IFCPRESENTATIONLAYERWITHSTYLE('Foo',$,(#13),$,.T.,.F.,.F.,());
```

### `attribute/presentation_layer_unknown_on` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/fail-attributes_with_a_logical_unknown_always_fail.ifc`
```step
/* ORIGINAL */
#1=IFCCARTESIANPOINT((0.,0.,0.));
#2=IFCPRESENTATIONLAYERWITHSTYLE('Foo',$,(#1),$,.U.,.F.,.F.,());
/* GENERATED */
#13=IFCCARTESIANPOINT((0.,0.,0.));
#14=IFCPRESENTATIONLAYERWITHSTYLE('Foo',$,(#13),$,.U.,.F.,.F.,());
```

### `attribute/quantity_count_zero` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-attributes_with_a_zero_number_have_meaning_and_should_pass.ifc`
```step
/* ORIGINAL */
#1=IFCQUANTITYCOUNT('Foobar',$,$,0.,$);
/* GENERATED */
#13=IFCQUANTITYCOUNT('Foobar',$,$,0.,$);
```

### `attribute/refraction_index_1234_5` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/invalid-only_specifically_formatted_numbers_are_allowed_2_4.ifc`
```step
/* ORIGINAL */
#1=IFCSURFACESTYLEREFRACTION(1234.5,$);
/* GENERATED */
#13=IFCSURFACESTYLEREFRACTION(1234.5,$);
```

### `attribute/refraction_index_42_3` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/fail-numeric_values_are_checked_using_type_casting_4_4.ifc`
```step
/* ORIGINAL */
#1=IFCSURFACESTYLEREFRACTION(42.3,$);
/* GENERATED */
#13=IFCSURFACESTYLEREFRACTION(42.3,$);
```

### `attribute/rel_connects_path_empty_priorities` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/fail-attributes_with_an_empty_list_always_fail.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCWALL('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$);
#3=IFCRELCONNECTSPATHELEMENTS('05rScmOVzMoQXOfbYdtLYj',$,$,$,$,#1,#2,(),(),.ATSTART.,.ATEND.);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCWALL('0H4H4H8Y8pCm000000000L',#6,$,$,$,$,$,$,$);
#23=IFCRELCONNECTSPATHELEMENTS('0H4H4H8Y8pCm000000000N',#6,$,$,$,#19,#21,(),(),.ATSTART.,.ATEND.);
```

### `attribute/stairflight_42_risers` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/invalid-integers_cannot_be_expressed_as_floating_point_numbers_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCSTAIRFLIGHT('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,42,$,$,$,$);
/* GENERATED */
#19=IFCSTAIRFLIGHT('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,42,$,$,$,$);
```

### `attribute/surface_style_diffuse_colour_ratio` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/invalid-value_checks_always_fail_for_selects.ifc`
```step
/* ORIGINAL */
#1=IFCCOLOURRGB($,1.,1.,1.);
#2=IFCSURFACESTYLERENDERING(#1,$,IFCNORMALISEDRATIOMEASURE(0.5),$,$,$,$,$,.FLAT.);
/* GENERATED */
#13=IFCCOLOURRGB($,1.,1.,1.);
#14=IFCSURFACESTYLERENDERING(#13,$,IFCNORMALISEDRATIOMEASURE(0.5),$,$,$,$,$,.FLAT.);
```

### `attribute/surface_style_diffuse_colour_rgb` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-attributes_with_a_select_referencing_an_object_should_pass.ifc`
```step
/* ORIGINAL */
#1=IFCCOLOURRGB($,1.,1.,1.);
#2=IFCCOLOURRGB($,1.,1.,1.);
#3=IFCSURFACESTYLERENDERING(#1,$,#2,$,$,$,$,$,.FLAT.);
/* GENERATED */
#13=IFCCOLOURRGB($,1.,1.,1.);
#14=IFCCOLOURRGB($,1.,1.,1.);
#15=IFCSURFACESTYLERENDERING(#13,$,#14,$,$,$,$,$,.FLAT.);
```

### `attribute/task_is_milestone_false` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/fail-booleans_must_be_specified_as_lowercase_strings_1_3.ifc`
```step
/* ORIGINAL */
#1=IFCTASK('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,.F.,$,$,$);
/* GENERATED */
#13=IFCTASK('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,.F.,$,$,$);
```

### `attribute/task_with_tasktime_milestone_false` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/invalid-value_checks_always_fail_for_objects.ifc`
```step
/* ORIGINAL */
#1=IFCTASKTIME($,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$);
#2=IFCTASK('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$,.F.,$,#1,$);
/* GENERATED */
#13=IFCTASKTIME($,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$);
#14=IFCTASK('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$,.F.,$,#13,$);
```

### `attribute/task_with_tasktime_milestone_true` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-attributes_referencing_an_object_should_pass.ifc`
```step
/* ORIGINAL */
#1=IFCTASKTIME($,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$);
#2=IFCTASK('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$,.T.,$,#1,$);
/* GENERATED */
#13=IFCTASKTIME($,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$,$);
#14=IFCTASK('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$,.T.,$,#13,$);
```

### `attribute/tasktime_duration_p0d` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-attributes_with_a_zero_duration_should_pass.ifc`
```step
/* ORIGINAL */
#1=IFCTASKTIME($,$,$,$,'P0D',$,$,$,$,$,$,$,$,$,$,$,$,$,$,$);
/* GENERATED */
#13=IFCTASKTIME($,$,$,$,'P0D',$,$,$,$,$,$,$,$,$,$,$,$,$,$,$);
```

### `attribute/tasktime_duration_p2d` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/fail-durations_are_treated_as_strings_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCTASKTIME('Name',$,$,$,'P2D',$,$,$,$,$,$,$,$,$,$,$,$,$,$,$);
/* GENERATED */
#13=IFCTASKTIME('Name',$,$,$,'P2D',$,$,$,$,$,$,$,$,$,$,$,$,$,$,$);
```

### `attribute/tasktime_duration_pt16h` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-durations_are_treated_as_strings_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCTASKTIME('Name',$,$,$,'PT16H',$,$,$,$,$,$,$,$,$,$,$,$,$,$,$);
/* GENERATED */
#13=IFCTASKTIME('Name',$,$,$,'PT16H',$,$,$,$,$,$,$,$,$,$,$,$,$,$,$);
```

### `attribute/tasktime_is_critical_false` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-attributes_with_a_boolean_false_should_pass.ifc`
```step
/* ORIGINAL */
#1=IFCTASKTIME($,$,$,$,$,$,$,$,$,$,$,$,$,.F.,$,$,$,$,$,$);
/* GENERATED */
#13=IFCTASKTIME($,$,$,$,$,$,$,$,$,$,$,$,$,.F.,$,$,$,$,$,$);
```

### `attribute/tasktime_is_critical_true` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-attributes_with_a_boolean_true_should_pass.ifc`
```step
/* ORIGINAL */
#1=IFCTASKTIME($,$,$,$,$,$,$,$,$,$,$,$,$,.T.,$,$,$,$,$,$);
/* GENERATED */
#13=IFCTASKTIME($,$,$,$,$,$,$,$,$,$,$,$,$,.T.,$,$,$,$,$,$);
```

### `attribute/wall_description_bar` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-name_restrictions_will_match_any_result_3_3.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,'Bar',$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,'Bar',$,$,$,$,$);
```

### `attribute/wall_name_empty` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/fail-an_optional_attribute_fails_if_empty.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'',$,$,$,$,$,$);
```

### `attribute/wall_name_foobar` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/fail-a_prohibited_facet_returns_the_opposite_of_a_required_facet.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'Foobar',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Foobar',$,$,$,$,$,$);
```

### `attribute/wall_name_lowercase_foobar` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/fail-attributes_should_check_strings_case_sensitively_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'foobar',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'foobar',$,$,$,$,$,$);
```

### `attribute/wall_name_non_ascii` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-non_ascii_characters_are_treated_without_encoding.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'\X2\266B\X0\Don''t\X2\00C4\X0\rgerh\X2\00F4\X0\tel\X2\040A04350442\X0\',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'\X2\266B\X0\Don''t\X2\00C4\X0\rgerh\X2\00F4\X0\tel\X2\040A04350442\X0\',$,$,$,$,$,$);
```

### `attribute/wall_with_walltype_description_foobar` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/fail-attributes_are_not_inherited_by_the_occurrence.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCWALLTYPE('0eA6m4fELI9QBIhP3wiLAp',$,$,'Foobar',$,$,$,$,$,.ELEMENTEDWALL.);
#3=IFCRELDEFINESBYTYPE('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCWALLTYPE('0H4H4H8Y8pCm000000000J',#6,$,'Foobar',$,$,$,$,$,.ELEMENTEDWALL.);
#20=IFCWALL('0H4H4H8Y8pCm000000000K',#6,$,$,$,$,$,$,$);
#22=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000M',#6,$,$,(#20),#19);
```

---
## Theme: `classification`

### `classification/multi_entity_classifications` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/classification/fail-a_classification_facet_with_no_data_matches_any_classification_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCPROJECT('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCCLASSIFICATION($,$,$,'Foobar',$,$,$);
#3=IFCRELASSOCIATESCLASSIFICATION('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCWALL('3Agm079vPIYBL4JExVrhD5',$,$,$,$,$,$,$,$);
#5=IFCSLAB('0BbkGoC6vPvRW13UT7D8zH',$,$,$,$,$,$,$,$);
#6=IFCCLASSIFICATIONREFERENCE($,'1',$,#2,$,$);
#7=IFCRELASSOCIATESCLASSIFICATION('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,(#5),#6);
#8=IFCCOLUMN('16MocU_IDOF8_x3Iqllz0d',$,$,$,$,$,$,$,$);
#9=IFCCLASSIFICATIONREFERENCE($,'11',$,#2,$,$);
#10=IFCRELASSOCIATESCLASSIFICATION('0WTUhjMwvT39YBFH2pryoM',$,$,$,(#8),#9);
#11=IFCBEAM('1n81bO_6nGjgypJwWUVavJ',$,$,$,$,$,$,$,$);
#12=IFCCLASSIFICATIONREFERENCE($,'22',$,#13,$,$);
#13=IFCCLASSIFICATIONREFERENCE($,'2',$,#2,$,$);
#15=IFCRELASSOCIATESCLASSIFICATION('2jG7cjHsrIUfgKVktNgbzi',$,$,$,(#11),#12);
#16=IFCMATERIAL('Material',$,$);
#17=IFCEXTERNALREFERENCERELATIONSHIP($,$,#6,(#16));
/* GENERATED */
#12=IFCPROJECT('0H4H4H8Y8pCm000000000C',#6,'IDS Test Project',$,$,$,$,$,#7);
#19=IFCCLASSIFICATION('buildingSMART','1.0',$,'Foobar',$,$,$);
#20=IFCRELASSOCIATESCLASSIFICATION('0H4H4H8Y8pCm000000000K',#6,$,$,(#12),#19);
#21=IFCWALL('0H4H4H8Y8pCm000000000L',#6,$,$,$,$,$,$,$);
#23=IFCCLASSIFICATIONREFERENCE($,'1',$,#19,$,$);
#24=IFCSLAB('0H4H4H8Y8pCm000000000O',#6,$,$,$,$,$,$,$);
#26=IFCRELASSOCIATESCLASSIFICATION('0H4H4H8Y8pCm000000000Q',#6,$,$,(#24),#23);
#27=IFCCLASSIFICATIONREFERENCE($,'11',$,#19,$,$);
#28=IFCCOLUMN('0H4H4H8Y8pCm000000000S',#6,$,$,$,$,$,$,$);
#30=IFCRELASSOCIATESCLASSIFICATION('0H4H4H8Y8pCm000000000U',#6,$,$,(#28),#27);
#31=IFCCLASSIFICATIONREFERENCE($,'2',$,#19,$,$);
#32=IFCCLASSIFICATIONREFERENCE($,'22',$,#31,$,$);
#33=IFCBEAM('0H4H4H8Y8pCm000000000X',#6,$,$,$,$,$,$,$);
#35=IFCRELASSOCIATESCLASSIFICATION('0H4H4H8Y8pCm000000000Z',#6,$,$,(#33),#32);
#36=IFCMATERIAL('Material',$,$);
#37=IFCEXTERNALREFERENCERELATIONSHIP($,$,#23,(#36));
```

### `classification/project_classification_expected_value` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/classification/pass-an_optional_classification_value_passes_if_specified.ifc`
```step
/* ORIGINAL */
#1=IFCPROJECT('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCCLASSIFICATION($,$,$,'ExpectedValue',$,$,$);
#3=IFCRELASSOCIATESCLASSIFICATION('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCWALL('3Agm079vPIYBL4JExVrhD5',$,$,$,$,$,$,$,$);
/* GENERATED */
#12=IFCPROJECT('0H4H4H8Y8pCm000000000C',#6,'IDS Test Project',$,$,$,$,$,#7);
#19=IFCCLASSIFICATION($,$,$,'ExpectedValue',$,$,$);
#20=IFCRELASSOCIATESCLASSIFICATION('0H4H4H8Y8pCm000000000K',#6,$,$,(#12),#19);
#21=IFCWALL('0H4H4H8Y8pCm000000000L',#6,$,$,$,$,$,$,$);
```

### `classification/project_classification_null_name` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/classification/pass-an_optional_classification_value_passes_if_null.ifc`
```step
/* ORIGINAL */
#1=IFCPROJECT('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCCLASSIFICATION($,$,$,$,$,$,$);
#3=IFCRELASSOCIATESCLASSIFICATION('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCWALL('3Agm079vPIYBL4JExVrhD5',$,$,$,$,$,$,$,$);
/* GENERATED */
#12=IFCPROJECT('0H4H4H8Y8pCm000000000C',#6,'IDS Test Project',$,$,$,$,$,#7);
#19=IFCCLASSIFICATION($,$,$,'ProjectSystem',$,$,$);
#20=IFCRELASSOCIATESCLASSIFICATION('0H4H4H8Y8pCm000000000K',#6,$,$,(#12),#19);
#21=IFCWALL('0H4H4H8Y8pCm000000000L',#6,$,$,$,$,$,$,$);
```

### `classification/wall_classification_empty_name` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/classification/fail-an_optional_classification_value_fails_if_no_match.ifc`
```step
/* ORIGINAL */
#2=IFCCLASSIFICATION($,$,$,'',$,$,$);
#3=IFCRELASSOCIATESCLASSIFICATION('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#4),#2);
#4=IFCWALL('3Agm079vPIYBL4JExVrhD5',$,$,$,$,$,$,$,$);
/* GENERATED */
#19=IFCCLASSIFICATION($,$,$,'',$,$,$);
#20=IFCWALL('0H4H4H8Y8pCm000000000K',#6,$,$,$,$,$,$,$);
#22=IFCRELASSOCIATESCLASSIFICATION('0H4H4H8Y8pCm000000000M',#6,$,$,(#20),#19);
```

### `classification/wall_overrides_type_classification` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/classification/fail-occurrences_override_the_type_classification_per_system_2_3.ifc`
```step
/* ORIGINAL */
#1=IFCCLASSIFICATION($,$,$,'Foobar',$,$,$);
#2=IFCCLASSIFICATIONREFERENCE($,'11',$,#1,$,$);
#3=IFCRELASSOCIATESCLASSIFICATION('0WTUhjMwvT39YBFH2pryoM',$,$,$,(#4),#2);
#4=IFCWALL('3qs_CEYznSwfyPnfvmY$jn',$,'Wall',$,$,$,$,$,$);
#5=IFCWALLTYPE('2J464n_AnPNgUfYvzrChAh',$,'Type',$,$,$,$,$,$,.ELEMENTEDWALL.);
#6=IFCRELDEFINESBYTYPE('3NmyAazpzLq8cIG7JPLlM9',$,$,$,(#4),#5);
#7=IFCCLASSIFICATION($,$,$,'Foobaz',$,$,$);
#8=IFCCLASSIFICATIONREFERENCE($,'X',$,#7,$,$);
#9=IFCRELASSOCIATESCLASSIFICATION('21nBfU8VHIqvcR36t_P1iE',$,$,$,(#5),#8);
/* GENERATED */
#19=IFCCLASSIFICATION('buildingSMART','1.0',$,'Foobar',$,$,$);
#20=IFCCLASSIFICATION('buildingSMART','1.0',$,'Foobaz',$,$,$);
#21=IFCCLASSIFICATIONREFERENCE($,'X',$,#20,$,$);
#22=IFCWALLTYPE('0H4H4H8Y8pCm000000000M',#6,'Type',$,$,$,$,$,$,.ELEMENTEDWALL.);
#23=IFCRELASSOCIATESCLASSIFICATION('0H4H4H8Y8pCm000000000N',#6,$,$,(#22),#21);
#24=IFCWALL('0H4H4H8Y8pCm000000000O',#6,'Wall',$,$,$,$,$,$);
#26=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000Q',#6,$,$,(#24),#22);
#27=IFCCLASSIFICATIONREFERENCE($,'11',$,#19,$,$);
#28=IFCRELASSOCIATESCLASSIFICATION('0H4H4H8Y8pCm000000000S',#6,$,$,(#24),#27);
```

---
## Theme: `entity`

### `entity/beam_minimal` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/invalid-entities_can_be_specified_as_an_enumeration_3_3.ifc`
```step
/* ORIGINAL */
#1=IFCBEAM('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
/* GENERATED */
#19=IFCBEAM('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
```

### `entity/ifc2x3_flowterminal_air_01` (`IFC2X3`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/pass-in_ifc2x3_an_airterminal_can_be_checked_by_name_via_the_type_mapping_table_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCFLOWTERMINAL('3R4sKXi15AFOaWD52W39Kl',$,'AIR-01',$,$,$,$,$);
#2=IFCAIRTERMINALTYPE('02YKwvKtL9hQvZRwgYyxYO',$,$,$,$,$,$,$,$,$);
#3=IFCRELDEFINESBYTYPE('0qjiMjAkj1BQ_6LVIsbeo6',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCAIRTERMINALTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$,.NOTDEFINED.);
#20=IFCFLOWTERMINAL('0H4H4H8Y8pCm000000000K',#6,'AIR-01',$,$,$,$,$);
#22=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000M',#6,$,$,(#20),#19);
```

### `entity/ifc2x3_flowterminal_airterminaltype_diffuser` (`IFC2X3`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/fail-in_ifc2x3_a_user_defined_airterminal_predefined_type_resolves_via_the_type_mapping_table_2_2.ifc`
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/pass-in_ifc2x3_an_airterminal_predefined_type_resolves_via_the_type_mapping_table_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCFLOWTERMINAL('11C92urGj4PQaK1OBBiGCs',$,$,$,$,$,$,$);
#2=IFCAIRTERMINALTYPE('2UBRzZtXT2PhMBe36A7LGN',$,$,$,$,$,$,$,$,.DIFFUSER.);
#3=IFCRELDEFINESBYTYPE('2cocz3LlfB0wld0Eq66x$S',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCAIRTERMINALTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$,.DIFFUSER.);
#20=IFCFLOWTERMINAL('0H4H4H8Y8pCm000000000K',#6,$,$,$,$,$,$);
#22=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000M',#6,$,$,(#20),#19);
```

### `entity/ifc2x3_flowterminal_airterminaltype_grille` (`IFC2X3`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/fail-in_ifc2x3_an_airterminal_predefined_type_resolves_via_the_type_mapping_table_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCFLOWTERMINAL('0RpJAGNMLEZQGDhKiGhGk9',$,$,$,$,$,$,$);
#2=IFCAIRTERMINALTYPE('2007Eo__HFNOQ9boqcYL19',$,$,$,$,$,$,$,$,.GRILLE.);
#3=IFCRELDEFINESBYTYPE('3IaY0uquH6XPmXmLftbg4a',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCAIRTERMINALTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$,.GRILLE.);
#20=IFCFLOWTERMINAL('0H4H4H8Y8pCm000000000K',#6,$,$,$,$,$,$);
#22=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000M',#6,$,$,(#20),#19);
```

### `entity/ifc2x3_flowterminal_airterminaltype_unset` (`IFC2X3`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/pass-in_ifc2x3_there_must_be_an_airterminal_per_the_type_mapping_table_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCFLOWTERMINAL('2150inZ7vCmB5nlH3oCD_7',$,$,$,$,$,$,$);
#2=IFCAIRTERMINALTYPE('02pWrE7HH2vQZNKrvqSLzl',$,$,$,$,$,$,$,$,$);
#3=IFCRELDEFINESBYTYPE('2r4tyDB$zCTRafoSuQeTAL',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCAIRTERMINALTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$,.NOTDEFINED.);
#20=IFCFLOWTERMINAL('0H4H4H8Y8pCm000000000K',#6,$,$,$,$,$,$);
#22=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000M',#6,$,$,(#20),#19);
```

### `entity/ifc2x3_flowterminal_airterminaltype_userdefined` (`IFC2X3`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/pass-in_ifc2x3_a_user_defined_airterminal_predefined_type_resolves_via_the_type_mapping_table_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCFLOWTERMINAL('277jdYaJL5X85dRV6V8a65',$,$,$,$,$,$,$);
#2=IFCAIRTERMINALTYPE('0uAOzxwov2_uqEEukcihfd',$,$,$,$,$,$,$,'CUSTOM-VENT',.USERDEFINED.);
#3=IFCRELDEFINESBYTYPE('2zRJNm_Lv1CRbxflcpRLA0',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCAIRTERMINALTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,'CUSTOM-VENT',.USERDEFINED.);
#20=IFCFLOWTERMINAL('0H4H4H8Y8pCm000000000K',#6,$,$,$,$,$,$);
#22=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000M',#6,$,$,(#20),#19);
```

### `entity/ifc2x3_flowterminal_term_01` (`IFC2X3`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/fail-in_ifc2x3_an_airterminal_can_be_checked_by_name_via_the_type_mapping_table_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCFLOWTERMINAL('0ou5T2oGnBneTBhyUU15ge',$,'TERM-01',$,$,$,$,$);
#2=IFCAIRTERMINALTYPE('2mzNicYsf4qQh85_dP6ZUE',$,$,$,$,$,$,$,$,$);
#3=IFCRELDEFINESBYTYPE('1jPWxWbXz9eeG4TL9DC36M',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCAIRTERMINALTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$,.NOTDEFINED.);
#20=IFCFLOWTERMINAL('0H4H4H8Y8pCm000000000K',#6,'TERM-01',$,$,$,$,$);
#22=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000M',#6,$,$,(#20),#19);
```

### `entity/ifc2x3_wall_minimal` (`IFC2X3`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/fail-in_ifc2x3_there_must_be_an_airterminal_per_the_type_mapping_table_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1QkUE_XAzDd8m3lpLgR$dB',$,$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$);
```

### `entity/slab_minimal` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/invalid-an_entity_not_matching_the_specified_class_should_fail.ifc`
```step
/* ORIGINAL */
#1=IFCSLAB('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
/* GENERATED */
#19=IFCSLAB('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
```

### `entity/tasktype_userdefined_tasky` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/pass-a_predefined_type_may_specify_a_user_defined_process_type.ifc`
```step
/* ORIGINAL */
#1=IFCTASKTYPE('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,'TASKY',.USERDEFINED.,$);
/* GENERATED */
#19=IFCTASKTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,'TASKY',.USERDEFINED.,$);
```

### `entity/wall_inherits_type_predefined_x` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/pass-inherited_predefined_types_should_pass.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCWALLTYPE('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,'X',.USERDEFINED.);
#3=IFCRELDEFINESBYTYPE('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCWALLTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,'X',.USERDEFINED.);
#20=IFCWALL('0H4H4H8Y8pCm000000000K',#6,$,$,$,$,$,$,$);
#22=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000M',#6,$,$,(#20),#19);
```

### `entity/wall_overrides_type_predefined_x` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/pass-overridden_predefined_types_should_pass.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,'X',$,$,$,.USERDEFINED.);
#2=IFCWALLTYPE('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$,.NOTDEFINED.);
#3=IFCRELDEFINESBYTYPE('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCWALLTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$,.NOTDEFINED.);
#20=IFCWALL('0H4H4H8Y8pCm000000000K',#6,$,$,'X',$,$,$,.USERDEFINED.);
#22=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000M',#6,$,$,(#20),#19);
```

### `entity/wall_partitioning` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/fail-an_entity_not_matching_a_specified_predefined_type_will_fail.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,.PARTITIONING.);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,.PARTITIONING.);
```

### `entity/wall_solidwall` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/fail-a_predefined_type_from_an_enumeration_must_be_uppercase.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,.SOLIDWALL.);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,.SOLIDWALL.);
```

### `entity/wall_userdefined_bazfoo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/fail-restrictions_can_be_specified_for_the_predefined_type_3_3.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,'BAZFOO',$,$,$,.USERDEFINED.);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,'BAZFOO',$,$,$,.USERDEFINED.);
```

### `entity/wall_userdefined_foobar` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/pass-restrictions_can_be_specified_for_the_predefined_type_1_3.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,'FOOBAR',$,$,$,.USERDEFINED.);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,'FOOBAR',$,$,$,.USERDEFINED.);
```

### `entity/wall_userdefined_foobaz` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/pass-restrictions_can_be_specified_for_the_predefined_type_2_3.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,'FOOBAZ',$,$,$,.USERDEFINED.);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,'FOOBAZ',$,$,$,.USERDEFINED.);
```

### `entity/wall_userdefined_lowercase_waldo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/fail-user_defined_types_are_checked_case_sensitively.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,'waldo',$,$,$,.USERDEFINED.);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,'waldo',$,$,$,.USERDEFINED.);
```

### `entity/wall_userdefined_waldo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/pass-a_predefined_type_may_specify_a_user_defined_object_type.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,'WALDO',$,$,$,.USERDEFINED.);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,'WALDO',$,$,$,.USERDEFINED.);
```

### `entity/wallstandardcase_minimal` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/invalid-subclasses_are_not_considered_as_matching.ifc`
```step
/* ORIGINAL */
#1=IFCWALLSTANDARDCASE('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALLSTANDARDCASE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
```

### `entity/walltype_elementedwall` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/pass-entities_can_be_specified_as_a_xsd_regex_pattern_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCWALLTYPE('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,.ELEMENTEDWALL.);
/* GENERATED */
#19=IFCWALLTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$,.ELEMENTEDWALL.);
```

### `entity/walltype_userdefined_waldo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/entity/pass-a_predefined_type_may_specify_a_user_defined_element_type.ifc`
```step
/* ORIGINAL */
#1=IFCWALLTYPE('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,'WALDO',.USERDEFINED.);
/* GENERATED */
#19=IFCWALLTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,'WALDO',.USERDEFINED.);
```

---
## Theme: `ids`

### `ids/slab_name_waldo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/ids/fail-required_specifications_need_at_least_one_applicable_entity_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCSLAB('1hqIFTRjfV6AWq_bMtnZwI',$,'Waldo',$,$,$,$,$,$);
/* GENERATED */
#19=IFCSLAB('0H4H4H8Y8pCm000000000J',#6,'Waldo',$,$,$,$,$,$);
```

### `ids/two_walls_both_waldo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/ids/pass-a_minimal_ids_can_check_a_minimal_ifc_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'Waldo',$,$,$,$,$,$);
#2=IFCWALL('0eA6m4fELI9QBIhP3wiLAp',$,'Waldo',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Waldo',$,$,$,$,$,$);
#21=IFCWALL('0H4H4H8Y8pCm000000000L',#6,'Waldo',$,$,$,$,$,$);
```

### `ids/two_walls_one_waldo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/ids/fail-a_minimal_ids_can_check_a_minimal_ifc_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCWALL('0eA6m4fELI9QBIhP3wiLAp',$,'Waldo',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCWALL('0H4H4H8Y8pCm000000000L',#6,'Waldo',$,$,$,$,$,$);
```

### `ids/wall_name_waldo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/ids/fail-a_specification_passes_only_if_all_requirements_pass_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'Waldo',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Waldo',$,$,$,$,$,$);
```

### `ids/wall_name_waldo_desc_foobar` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/ids/pass-a_specification_passes_only_if_all_requirements_pass_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'Waldo','Foobar',$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Waldo','Foobar',$,$,$,$,$);
```

---
## Theme: `material`

### `material/wall_constituent_cat_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_constituent_category_in_a_constituent_set_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALCONSTITUENTSET('Unnamed',$,(#5));
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Unnamed',$,$);
#5=IFCMATERIALCONSTITUENT('Bar',$,#4,$,'Foo');
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALCONSTITUENTSET('Unnamed',$,(#23));
#22=IFCMATERIAL('Unnamed',$,$);
#23=IFCMATERIALCONSTITUENT('Bar',$,#22,$,'Foo');
#24=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000O',#6,$,$,(#19),#21);
```

### `material/wall_constituent_name_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_constituent_name_in_a_constituent_set_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALCONSTITUENTSET('Unnamed',$,(#5));
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Unnamed',$,$);
#5=IFCMATERIALCONSTITUENT('Foo',$,#4,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALCONSTITUENTSET('Unnamed',$,(#23));
#22=IFCMATERIAL('Unnamed',$,$);
#23=IFCMATERIALCONSTITUENT('Foo',$,#22,$,$);
#24=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000O',#6,$,$,(#19),#21);
```

### `material/wall_constituent_set_empty` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/fail-a_constituent_set_with_no_data_will_fail_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALCONSTITUENTSET('Unnamed',$,$);
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALCONSTITUENTSET('Unnamed',$,$);
#22=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
```

### `material/wall_constituent_set_mat_cat_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_material_category_in_a_constituent_set_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALCONSTITUENTSET('Unnamed',$,(#5));
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Bar',$,'Foo');
#5=IFCMATERIALCONSTITUENT('Bar',$,#4,$,'Bar');
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALCONSTITUENTSET('Unnamed',$,(#23));
#22=IFCMATERIAL('Bar',$,'Foo');
#23=IFCMATERIALCONSTITUENT('Bar',$,#22,$,'Bar');
#24=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000O',#6,$,$,(#19),#21);
```

### `material/wall_constituent_set_mat_name_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_material_name_in_a_constituent_set_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALCONSTITUENTSET('Unnamed',$,(#5));
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Foo',$,$);
#5=IFCMATERIALCONSTITUENT('Bar',$,#4,$,'Bar');
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALCONSTITUENTSET('Unnamed',$,(#23));
#22=IFCMATERIAL('Foo',$,$);
#23=IFCMATERIALCONSTITUENT('Bar',$,#22,$,'Bar');
#24=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000O',#6,$,$,(#19),#21);
```

### `material/wall_inherits_type_material_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-occurrences_can_inherit_materials_from_their_types.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCWALLTYPE('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$,.ELEMENTEDWALL.);
#3=IFCRELDEFINESBYTYPE('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Foo',$,$);
#5=IFCRELASSOCIATESMATERIAL('0BbkGoC6vPvRW13UT7D8zH',$,$,$,(#2),#4);
/* GENERATED */
#19=IFCWALLTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$,.ELEMENTEDWALL.);
#20=IFCMATERIAL('Foo',$,$);
#21=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000L',#6,$,$,(#19),#20);
#22=IFCWALL('0H4H4H8Y8pCm000000000M',#6,$,$,$,$,$,$,$);
#24=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000O',#6,$,$,(#22),#19);
```

### `material/wall_layer_cat_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_layer_category_in_a_layer_set_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALLAYERSET((#5),'Unnamed',$);
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Unnamed',$,$);
#5=IFCMATERIALLAYER(#4,1.,$,'Bar',$,'Foo',$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALLAYERSET((#23),'Unnamed',$);
#22=IFCMATERIAL('Unnamed',$,$);
#23=IFCMATERIALLAYER(#22,1.,$,'Bar',$,'Foo',$);
#24=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000O',#6,$,$,(#19),#21);
```

### `material/wall_layer_name_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_layer_name_in_a_layer_set_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALLAYERSET((#5),'Unnamed',$);
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Unnamed',$,$);
#5=IFCMATERIALLAYER(#4,1.,$,'Foo',$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALLAYERSET((#23),'Unnamed',$);
#22=IFCMATERIAL('Unnamed',$,$);
#23=IFCMATERIALLAYER(#22,1.,$,'Foo',$,$,$);
#24=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000O',#6,$,$,(#19),#21);
```

### `material/wall_layer_set_bar_layer_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-a_layer_set_name_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALLAYERSET((#5),'Bar',$);
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Unnamed',$,$);
#5=IFCMATERIALLAYER(#4,1.,$,'Foo',$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALLAYERSET((#23),'Bar',$);
#22=IFCMATERIAL('Unnamed',$,$);
#23=IFCMATERIALLAYER(#22,1.,$,'Foo',$,$,$);
#24=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000O',#6,$,$,(#19),#21);
```

### `material/wall_layer_set_mat_cat_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_material_category_in_a_layer_set_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALLAYERSET((#5),'Unnamed',$);
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Bar',$,'Foo');
#5=IFCMATERIALLAYER(#4,1.,$,'Bar',$,'Bar',$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALLAYERSET((#23),'Unnamed',$);
#22=IFCMATERIAL('Bar',$,'Foo');
#23=IFCMATERIALLAYER(#22,1.,$,'Bar',$,'Bar',$);
#24=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000O',#6,$,$,(#19),#21);
```

### `material/wall_layer_set_mat_name_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_material_name_in_a_layer_set_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALLAYERSET((#5),'Unnamed',$);
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Foo',$,$);
#5=IFCMATERIALLAYER(#4,1.,$,'Bar',$,'Bar',$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALLAYERSET((#23),'Unnamed',$);
#22=IFCMATERIAL('Foo',$,$);
#23=IFCMATERIALLAYER(#22,1.,$,'Bar',$,'Bar',$);
#24=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000O',#6,$,$,(#19),#21);
```

### `material/wall_material_bar_cat_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-a_material_category_may_pass_the_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIAL('Bar',$,'Foo');
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIAL('Bar',$,'Foo');
#22=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
```

### `material/wall_material_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-a_material_name_may_pass_the_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIAL('Foo',$,$);
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIAL('Foo',$,$);
#22=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
```

### `material/wall_material_list_cat_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_material_category_in_a_list_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALLIST((#4));
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Bar',$,'Foo');
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALLIST((#22));
#22=IFCMATERIAL('Bar',$,'Foo');
#23=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000N',#6,$,$,(#19),#21);
```

### `material/wall_material_list_concrete` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/fail-a_material_list_with_no_data_will_fail_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('05rScmOVzMoQXOfbYdtLYj',$,$,$,$,$,$,$,$);
#2=IFCMATERIALLIST((#4));
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Concrete',$,'CONCRETE');
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALLIST((#22));
#22=IFCMATERIAL('Concrete',$,'CONCRETE');
#23=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000N',#6,$,$,(#19),#21);
```

### `material/wall_material_list_name_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_material_name_in_a_list_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALLIST((#4));
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Foo',$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALLIST((#22));
#22=IFCMATERIAL('Foo',$,$);
#23=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000N',#6,$,$,(#19),#21);
```

### `material/wall_material_no_match` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/fail-an_optional_material_fails_if_no_value_matches.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIAL('No match',$,$);
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIAL('No match',$,$);
#22=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
```

### `material/wall_material_unnamed` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/fail-a_prohibited_facet_returns_the_opposite_of_a_required_facet.ifc`
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/fail-material_with_no_data_will_fail_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIAL('Unnamed',$,$);
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIAL('Unnamed',$,$);
#22=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
```

### `material/wall_overrides_type_material_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-occurrences_can_override_materials_from_their_types.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCWALLTYPE('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$,.ELEMENTEDWALL.);
#3=IFCRELDEFINESBYTYPE('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Bar',$,$);
#5=IFCRELASSOCIATESMATERIAL('0BbkGoC6vPvRW13UT7D8zH',$,$,$,(#2),#4);
#6=IFCMATERIAL('Foo',$,$);
#7=IFCRELASSOCIATESMATERIAL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,(#1),#6);
/* GENERATED */
#19=IFCWALLTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$,.ELEMENTEDWALL.);
#20=IFCMATERIAL('Bar',$,$);
#21=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000L',#6,$,$,(#19),#20);
#22=IFCWALL('0H4H4H8Y8pCm000000000M',#6,$,$,$,$,$,$,$);
#24=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000O',#6,$,$,(#22),#19);
#25=IFCMATERIAL('Foo',$,$);
#26=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000Q',#6,$,$,(#22),#25);
```

### `material/wall_profile_cat_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_profile_category_in_a_profile_set_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALPROFILESET('Unnamed',$,(#5),$);
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Unnamed',$,$);
#5=IFCMATERIALPROFILE('Bar',$,#4,#6,$,'Foo');
#6=IFCCIRCLEPROFILEDEF(.AREA.,$,$,1.);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALPROFILESET('Unnamed',$,(#24),$);
#22=IFCMATERIAL('Unnamed',$,$);
#23=IFCCIRCLEPROFILEDEF(.AREA.,$,$,1.);
#24=IFCMATERIALPROFILE('Bar',$,#22,#23,$,'Foo');
#25=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000P',#6,$,$,(#19),#21);
```

### `material/wall_profile_name_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_profile_name_in_a_profile_set_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALPROFILESET('Unnamed',$,(#5),$);
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Unnamed',$,$);
#5=IFCMATERIALPROFILE('Foo',$,#4,#6,$,$);
#6=IFCCIRCLEPROFILEDEF(.AREA.,$,$,1.);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALPROFILESET('Unnamed',$,(#24),$);
#22=IFCMATERIAL('Unnamed',$,$);
#23=IFCCIRCLEPROFILEDEF(.AREA.,$,$,1.);
#24=IFCMATERIALPROFILE('Foo',$,#22,#23,$,$);
#25=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000P',#6,$,$,(#19),#21);
```

### `material/wall_profile_set_mat_cat_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_material_category_in_a_profile_set_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALPROFILESET('Unnamed',$,(#5),$);
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Bar',$,'Foo');
#5=IFCMATERIALPROFILE('Bar',$,#4,#6,$,'Bar');
#6=IFCCIRCLEPROFILEDEF(.AREA.,$,$,1.);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALPROFILESET('Unnamed',$,(#24),$);
#22=IFCMATERIAL('Bar',$,'Foo');
#23=IFCCIRCLEPROFILEDEF(.AREA.,$,$,1.);
#24=IFCMATERIALPROFILE('Bar',$,#22,#23,$,'Bar');
#25=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000P',#6,$,$,(#19),#21);
```

### `material/wall_profile_set_mat_name_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/material/pass-any_material_name_in_a_profile_set_will_pass_a_value_check.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCMATERIALPROFILESET('Unnamed',$,(#5),$);
#3=IFCRELASSOCIATESMATERIAL('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
#4=IFCMATERIAL('Foo',$,$);
#5=IFCMATERIALPROFILE('Bar',$,#4,#6,$,'Bar');
#6=IFCCIRCLEPROFILEDEF(.AREA.,$,$,1.);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCMATERIALPROFILESET('Unnamed',$,(#24),$);
#22=IFCMATERIAL('Foo',$,$);
#23=IFCCIRCLEPROFILEDEF(.AREA.,$,$,1.);
#24=IFCMATERIALPROFILE('Bar',$,#22,#23,$,'Bar');
#25=IFCRELASSOCIATESMATERIAL('0H4H4H8Y8pCm000000000P',#6,$,$,(#19),#21);
```

---
## Theme: `partof`

### `partof/accessory_nested_in_furniture` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/fail-any_nested_whole_fails_a_nest_relationship.ifc`
```step
/* ORIGINAL */
#1=IFCFURNITURE('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCDISCRETEACCESSORY('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$);
#3=IFCRELNESTS('05rScmOVzMoQXOfbYdtLYj',$,$,$,#1,(#2));
/* GENERATED */
#13=IFCFURNITURE('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$);
#14=IFCDISCRETEACCESSORY('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$);
#15=IFCRELNESTS('0H4H4H8Y8pCm000000000F',#6,$,$,#13,(#14));
```

### `partof/accessory_nested_in_furniture_waterbottle` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/fail-the_nest_predefined_type_must_match_exactly_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCFURNITURE('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,'WATERBOTTLE',$,$,$,.USERDEFINED.);
#2=IFCDISCRETEACCESSORY('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$);
#3=IFCRELNESTS('05rScmOVzMoQXOfbYdtLYj',$,$,$,#1,(#2));
/* GENERATED */
#13=IFCFURNITURE('0H4H4H8Y8pCm000000000D',#6,$,$,'WATERBOTTLE',$,$,$,.USERDEFINED.);
#14=IFCDISCRETEACCESSORY('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$);
#15=IFCRELNESTS('0H4H4H8Y8pCm000000000F',#6,$,$,#13,(#14));
```

### `partof/assembly_and_group_unrelated` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/fail-a_non_grouped_element_fails_a_group_relationship.ifc`
```step
/* ORIGINAL */
#1=IFCELEMENTASSEMBLY('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,$);
#2=IFCGROUP('0eA6m4fELI9QBIhP3wiLAp',$,'Unnamed','',$);
/* GENERATED */
#13=IFCELEMENTASSEMBLY('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$);
#14=IFCGROUP('0H4H4H8Y8pCm000000000E',#6,'Unnamed','',$);
```

### `partof/assembly_and_space_unrelated` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/fail-any_contained_element_passes_a_containment_relationship_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCELEMENTASSEMBLY('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,$);
#2=IFCSPACE('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$,$,$);
/* GENERATED */
#13=IFCELEMENTASSEMBLY('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$);
#14=IFCSPACE('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$,$,$);
```

### `partof/assembly_and_wall_unrelated` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/fail-a_non_aggregated_element_fails_an_aggregate_relationship.ifc`
```step
/* ORIGINAL */
#1=IFCELEMENTASSEMBLY('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,$);
#2=IFCWALL('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$);
/* GENERATED */
#13=IFCELEMENTASSEMBLY('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$);
#14=IFCWALL('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$);
```

### `partof/assembly_contained_in_space` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/fail-the_container_entity_must_match_exactly_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCELEMENTASSEMBLY('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,$);
#2=IFCSPACE('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$,$,$);
#3=IFCRELCONTAINEDINSPATIALSTRUCTURE('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
/* GENERATED */
#13=IFCELEMENTASSEMBLY('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$);
#14=IFCSPACE('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$,$,$);
#15=IFCRELCONTAINEDINSPATIALSTRUCTURE('0H4H4H8Y8pCm000000000F',#6,$,$,(#13),#14);
```

### `partof/assembly_contained_in_space_burrow` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/fail-the_container_predefined_type_must_match_exactly_1_2.ifc`
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/pass-the_container_predefined_type_must_match_exactly_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCELEMENTASSEMBLY('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,$);
#2=IFCSPACE('0eA6m4fELI9QBIhP3wiLAp',$,$,$,'BURROW',$,$,$,$,.USERDEFINED.,$);
#3=IFCRELCONTAINEDINSPATIALSTRUCTURE('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),#2);
/* GENERATED */
#13=IFCELEMENTASSEMBLY('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$);
#14=IFCSPACE('0H4H4H8Y8pCm000000000E',#6,$,$,'BURROW',$,$,$,$,.USERDEFINED.,$);
#15=IFCRELCONTAINEDINSPATIALSTRUCTURE('0H4H4H8Y8pCm000000000F',#6,$,$,(#13),#14);
```

### `partof/assembly_grouped_in_group` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/pass-a_grouped_element_passes_a_group_relationship.ifc`
```step
/* ORIGINAL */
#1=IFCELEMENTASSEMBLY('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,$);
#2=IFCGROUP('0eA6m4fELI9QBIhP3wiLAp',$,'Unnamed','',$);
#3=IFCRELASSIGNSTOGROUP('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),$,#2);
/* GENERATED */
#13=IFCELEMENTASSEMBLY('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$);
#14=IFCGROUP('0H4H4H8Y8pCm000000000E',#6,'Unnamed','',$);
#15=IFCRELASSIGNSTOGROUP('0H4H4H8Y8pCm000000000F',#6,$,$,(#13),$,#14);
```

### `partof/assembly_grouped_in_inventory` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/fail-a_group_entity_must_match_exactly_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCELEMENTASSEMBLY('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,$);
#2=IFCINVENTORY('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$,$,$);
#3=IFCRELASSIGNSTOGROUP('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),$,#2);
/* GENERATED */
#13=IFCELEMENTASSEMBLY('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$);
#14=IFCINVENTORY('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$,$,$);
#15=IFCRELASSIGNSTOGROUP('0H4H4H8Y8pCm000000000F',#6,$,$,(#13),$,#14);
```

### `partof/assembly_grouped_in_inventory_bunny` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/invalid-a_group_predefined_type_must_match_exactly_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCELEMENTASSEMBLY('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,$);
#2=IFCINVENTORY('0eA6m4fELI9QBIhP3wiLAp',$,$,$,'BUNNY',.USERDEFINED.,$,$,$,$,$);
#3=IFCRELASSIGNSTOGROUP('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#1),$,#2);
/* GENERATED */
#13=IFCELEMENTASSEMBLY('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$);
#14=IFCINVENTORY('0H4H4H8Y8pCm000000000E',#6,$,$,'BUNNY',.USERDEFINED.,$,$,$,$,$);
#15=IFCRELASSIGNSTOGROUP('0H4H4H8Y8pCm000000000F',#6,$,$,(#13),$,#14);
```

### `partof/beam_aggregated_in_baseslab` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/fail-an_aggregate_may_specify_the_predefined_type_of_the_whole_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCSLAB('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,.BASESLAB.);
#2=IFCBEAM('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$);
#3=IFCRELAGGREGATES('05rScmOVzMoQXOfbYdtLYj',$,$,$,#1,(#2));
/* GENERATED */
#13=IFCSLAB('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,.BASESLAB.);
#14=IFCBEAM('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$);
#15=IFCRELAGGREGATES('0H4H4H8Y8pCm000000000F',#6,$,$,#13,(#14));
```

### `partof/beam_aggregated_in_slab` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/fail-an_aggregate_may_specify_the_entity_of_the_whole_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCSLAB('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCBEAM('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$);
#3=IFCRELAGGREGATES('05rScmOVzMoQXOfbYdtLYj',$,$,$,#1,(#2));
/* GENERATED */
#13=IFCSLAB('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$);
#14=IFCBEAM('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$);
#15=IFCRELAGGREGATES('0H4H4H8Y8pCm000000000F',#6,$,$,#13,(#14));
```

### `partof/beam_aggregated_in_space` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/fail-the_container_must_be_related_using_specified_relation_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCBEAM('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$);
#2=IFCSPACE('3Agm079vPIYBL4JExVrhD5',$,$,$,$,$,$,$,$,$,$);
#3=IFCRELAGGREGATES('05rScmOVzMoQXOfbYdtLYj',$,$,$,#2,(#1));
#10=IFCPROJECT('1eA6m4fELI9QBIhP3wiLAp',$,'TestProject',$,$,$,$,$,$);
#11=IFCRELAGGREGATES('2eA6m4fELI9QBIhP3wiLAp',$,$,$,#10,(#2));
/* GENERATED */
#12=IFCPROJECT('0H4H4H8Y8pCm000000000C',#6,'TestProject',$,$,$,$,$,#7);
#13=IFCSPACE('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$,$);
#14=IFCBEAM('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$);
#15=IFCRELAGGREGATES('0H4H4H8Y8pCm000000000F',#6,$,$,#12,(#13));
#16=IFCRELAGGREGATES('0H4H4H8Y8pCm000000000G',#6,$,$,#13,(#14));
```

### `partof/beam_aggregated_in_space_in_building` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/pass-the_containment_can_be_indirect_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCSPACE('3Agm079vPIYBL4JExVrhD5',$,$,$,$,$,$,$,$,$,$);
#2=IFCBEAM('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$);
#3=IFCRELAGGREGATES('05rScmOVzMoQXOfbYdtLYj',$,$,$,#1,(#2));
#4=IFCBUILDING('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,$,$,$);
#5=IFCRELAGGREGATES('15rScmOVzMoQXOfbYdtLYj',$,$,$,#4,(#1));
#10=IFCPROJECT('1eA6m4fELI9QBIhP3wiLAp',$,'TestProject',$,$,$,$,$,$);
#11=IFCRELAGGREGATES('2eA6m4fELI9QBIhP3wiLAp',$,$,$,#10,(#4));
/* GENERATED */
#12=IFCPROJECT('0H4H4H8Y8pCm000000000C',#6,'TestProject',$,$,$,$,$,#7);
#13=IFCBUILDING('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$,$,$);
#14=IFCSPACE('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$,$,$);
#15=IFCBEAM('0H4H4H8Y8pCm000000000F',#6,$,$,$,$,$,$,$);
#16=IFCRELAGGREGATES('0H4H4H8Y8pCm000000000G',#6,$,$,#12,(#13));
#17=IFCRELAGGREGATES('0H4H4H8Y8pCm000000000H',#6,$,$,#13,(#14));
#18=IFCRELAGGREGATES('0H4H4H8Y8pCm000000000I',#6,$,$,#14,(#15));
```

### `partof/beam_contained_in_space` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/pass-the_container_must_be_related_using_specified_relation_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCBEAM('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$);
#2=IFCSPACE('3Agm079vPIYBL4JExVrhD5',$,$,$,$,$,$,$,$,$,$);
#3=IFCRELCONTAINEDINSPATIALSTRUCTURE('0BbkGoC6vPvRW13UT7D8zH',$,$,$,(#1),#2);
#10=IFCPROJECT('1eA6m4fELI9QBIhP3wiLAp',$,'TestProject',$,$,$,$,$,$);
#11=IFCRELAGGREGATES('2eA6m4fELI9QBIhP3wiLAp',$,$,$,#10,(#2));
/* GENERATED */
#12=IFCPROJECT('0H4H4H8Y8pCm000000000C',#6,'TestProject',$,$,$,$,$,#7);
#13=IFCSPACE('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$,$);
#14=IFCBEAM('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$);
#15=IFCRELAGGREGATES('0H4H4H8Y8pCm000000000F',#6,$,$,#12,(#13));
#16=IFCRELCONTAINEDINSPATIALSTRUCTURE('0H4H4H8Y8pCm000000000G',#6,$,$,(#14),#13);
```

### `partof/beam_contained_in_space_in_building` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/fail-the_containment_can_be_indirect_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCSPACE('3Agm079vPIYBL4JExVrhD5',$,$,$,$,$,$,$,$,$,$);
#2=IFCBEAM('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$);
#3=IFCRELCONTAINEDINSPATIALSTRUCTURE('05rScmOVzMoQXOfbYdtLYj',$,$,$,(#2),#1);
#4=IFCBUILDING('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,$,$,$);
#5=IFCRELAGGREGATES('0BbkGoC6vPvRW13UT7D8zH',$,$,$,#4,(#1));
#10=IFCPROJECT('1eA6m4fELI9QBIhP3wiLAp',$,'TestProject',$,$,$,$,$,$);
#11=IFCRELAGGREGATES('2eA6m4fELI9QBIhP3wiLAp',$,$,$,#10,(#4));
/* GENERATED */
#12=IFCPROJECT('0H4H4H8Y8pCm000000000C',#6,'TestProject',$,$,$,$,$,#7);
#13=IFCBUILDING('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$,$,$);
#14=IFCSPACE('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$,$,$);
#15=IFCBEAM('0H4H4H8Y8pCm000000000F',#6,$,$,$,$,$,$,$);
#16=IFCRELAGGREGATES('0H4H4H8Y8pCm000000000G',#6,$,$,#12,(#13));
#17=IFCRELAGGREGATES('0H4H4H8Y8pCm000000000H',#6,$,$,#13,(#14));
#18=IFCRELCONTAINEDINSPATIALSTRUCTURE('0H4H4H8Y8pCm000000000I',#6,$,$,(#15),#14);
```

### `partof/beam_in_slab_in_assembly` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/pass-an_aggregate_entity_may_pass_any_ancestral_whole_passes.ifc`
```step
/* ORIGINAL */
#1=IFCELEMENTASSEMBLY('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,$);
#2=IFCSLAB('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$);
#3=IFCBEAM('05rScmOVzMoQXOfbYdtLYj',$,$,$,$,$,$,$,$);
#4=IFCRELAGGREGATES('3Agm079vPIYBL4JExVrhD5',$,$,$,#1,(#2));
#5=IFCRELAGGREGATES('0BbkGoC6vPvRW13UT7D8zH',$,$,$,#2,(#3));
/* GENERATED */
#13=IFCELEMENTASSEMBLY('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$);
#14=IFCSLAB('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$);
#15=IFCBEAM('0H4H4H8Y8pCm000000000F',#6,$,$,$,$,$,$,$);
#16=IFCRELAGGREGATES('0H4H4H8Y8pCm000000000G',#6,$,$,#13,(#14));
#17=IFCRELAGGREGATES('0H4H4H8Y8pCm000000000H',#6,$,$,#14,(#15));
```

### `partof/fastener_in_accessory_in_furniture` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/pass-nesting_may_be_indirect.ifc`
```step
/* ORIGINAL */
#1=IFCFURNITURE('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
#2=IFCDISCRETEACCESSORY('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$);
#3=IFCMECHANICALFASTENER('05rScmOVzMoQXOfbYdtLYj',$,$,$,$,$,$,$,$,$,$);
#4=IFCRELNESTS('3Agm079vPIYBL4JExVrhD5',$,$,$,#1,(#2));
#5=IFCRELNESTS('0BbkGoC6vPvRW13UT7D8zH',$,$,$,#2,(#3));
/* GENERATED */
#13=IFCFURNITURE('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$);
#14=IFCDISCRETEACCESSORY('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$);
#15=IFCMECHANICALFASTENER('0H4H4H8Y8pCm000000000F',#6,$,$,$,$,$,$,$,$,$);
#16=IFCRELNESTS('0H4H4H8Y8pCm000000000G',#6,$,$,#13,(#14));
#17=IFCRELNESTS('0H4H4H8Y8pCm000000000H',#6,$,$,#14,(#15));
```

### `partof/wall_aggregated_in_assembly` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/partof/fail-a_prohibited_facet_returns_the_opposite_of_a_required_facet.ifc`
```step
/* ORIGINAL */
#1=IFCELEMENTASSEMBLY('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$,$);
#2=IFCWALL('0eA6m4fELI9QBIhP3wiLAp',$,$,$,$,$,$,$,$);
#3=IFCRELAGGREGATES('05rScmOVzMoQXOfbYdtLYj',$,$,$,#1,(#2));
/* GENERATED */
#13=IFCELEMENTASSEMBLY('0H4H4H8Y8pCm000000000D',#6,$,$,$,$,$,$,$,$);
#14=IFCWALL('0H4H4H8Y8pCm000000000E',#6,$,$,$,$,$,$,$);
#15=IFCRELAGGREGATES('0H4H4H8Y8pCm000000000F',#6,$,$,#13,(#14));
```

---
## Theme: `property`

### `property/door_panel_operation_swinging` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-predefined_properties_are_supported_but_discouraged_2_2.ifc`
```step
/* ORIGINAL */
#7=IFCDOOR('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$,$,$,$,$);
#8=IFCDOORPANELPROPERTIES('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,$,.SWINGING.,$,.LEFT.,$);
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
/* GENERATED */
#19=IFCDOOR('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$,$,$,$,$);
#21=IFCDOORPANELPROPERTIES('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,$,.SWINGING.,$,.LEFT.,$);
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
```

### `property/four_walltypes_fire_rating` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-properties_can_be_associated_to_relevant_object_types.ifc`
```step
/* ORIGINAL */
#1=IFCPROJECT('1GQEZ0MwD4ahKvualfHyAm',$,'TEST',$,$,$,$,(#10),#5);
#12=IFCSITE('2bkn_WDBH7RQpCyAUYCERG',$,'My Site',$,$,$,$,$,$,$,$,$,$,$);
#13=IFCBUILDING('27VrO8HaLDKA57J8adJhe8',$,'Building A',$,$,$,$,$,$,$,$,$);
#14=IFCBUILDINGSTOREY('2i$USS0Tj73geVelA0jId2',$,'Ground Floor',$,$,$,$,$,$,$);
#15=IFCRELAGGREGATES('24xgvmFD906vTUl5nlJL$H',$,$,$,#1,(#12));
#16=IFCRELAGGREGATES('0vfkDd1WT1aA8U_K3iLCvl',$,$,$,#12,(#13));
#17=IFCRELAGGREGATES('3pBNqWAFD97Ps61WpJkTbY',$,$,$,#13,(#14));
#18=IFCWALLTYPE('0$fEBCD6jEv9jpRUt3zkZz',$,'DEMO1',$,$,$,$,$,$,.NOTDEFINED.);
#19=IFCWALL('0CmsRNafDFERwQeQNUE1gy',$,'WALL 1',$,$,#42,#31,$,.NOTDEFINED.);
#20=IFCRELDEFINESBYTYPE('3EVY8iTa58TBY_rYn0YXoj',$,$,$,(#19),#18);
#37=IFCRELCONTAINEDINSPATIALSTRUCTURE('2YxdDanZb23AMToFp_OBMy',$,$,$,(#19,#44,#70,#96),#14);
#43=IFCWALLTYPE('1f5eb9nK1CMPeSaQZXnxap',$,'DEMO2',$,$,(#56),$,$,$,.NOTDEFINED.);
#44=IFCWALL('1wbudnTVz2N87TMdj7ddGh',$,'WALL 2',$,$,#68,#58,$,.NOTDEFINED.);
#45=IFCRELDEFINESBYTYPE('31rcZMmsD1iPx_OrHeumAw',$,$,$,(#44),#43);
#56=IFCPROPERTYSET('3zIozU7yP9zv1n9ja7GTc5',$,'Pset_WallCommon',$,(#57));
#57=IFCPROPERTYSINGLEVALUE('FireRating',$,IFCLABEL('-/-/-'),$);
#69=IFCWALLTYPE('3Ymap1J8fD$grTswMSn1Pj',$,'DEMO3',$,$,(#82),$,$,$,.NOTDEFINED.);
#70=IFCWALL('3TYh_KNxD7L8ThsAiLWIi7',$,'WALL 3',$,$,#94,#84,$,.NOTDEFINED.);
#71=IFCRELDEFINESBYTYPE('3s6W0qWcL6IvRH$BacBrdD',$,$,$,(#70),#69);
#82=IFCPROPERTYSET('3A4z0rxAL6vAhL0dFpUTgE',$,'Pset_WallCommon',$,(#83));
#83=IFCPROPERTYSINGLEVALUE('FireRating',$,IFCLABEL('120/120/120'),$);
#95=IFCWALLTYPE('1v0oUekInBbQ$b$56Yn_$z',$,'DEMO4',$,$,(#108),$,$,$,.NOTDEFINED.);
#96=IFCWALL('1iuBEMYbL5q8FLrEdzU7CF',$,'WALL 4',$,$,#120,#110,$,.NOTDEFINED.);
#97=IFCRELDEFINESBYTYPE('1I7kq7znL5bgDdg5cenpVo',$,$,$,(#96),#95);
#108=IFCPROPERTYSET('0ucEk2GmfET84nwHQE_lHA',$,'Pset_WallCommon',$,(#109));
#109=IFCPROPERTYSINGLEVALUE('FireRating',$,IFCLABEL('FOOBAR'),$);
/* GENERATED */
#12=IFCPROJECT('0H4H4H8Y8pCm000000000C',#6,'IDS Test Project',$,$,$,$,$,#7);
#19=IFCWALLTYPE('0H4H4H8Y8pCm000000000J',#6,'DEMO1',$,$,$,$,$,$,.NOTDEFINED.);
#20=IFCWALL('0H4H4H8Y8pCm000000000K',#6,'WALL 1',$,$,$,$,$,$);
#21=IFCRELCONTAINEDINSPATIALSTRUCTURE('0H4H4H8Y8pCm000000000L',#6,$,$,(#20),#15);
#22=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000M',#6,$,$,(#20),#19);
#23=IFCWALLTYPE('0H4H4H8Y8pCm000000000N',#6,'DEMO2',$,$,(#24),$,$,$,.NOTDEFINED.);
#24=IFCPROPERTYSET('0H4H4H8Y8pCm000000000O',#6,'Pset_WallCommon',$,(#25));
#25=IFCPROPERTYSINGLEVALUE('FireRating',$,IFCLABEL('-/-/-'),$);
#26=IFCWALL('0H4H4H8Y8pCm000000000Q',#6,'WALL 2',$,$,$,$,$,$);
#27=IFCRELCONTAINEDINSPATIALSTRUCTURE('0H4H4H8Y8pCm000000000R',#6,$,$,(#26),#15);
#28=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000S',#6,$,$,(#26),#23);
#29=IFCWALLTYPE('0H4H4H8Y8pCm000000000T',#6,'DEMO3',$,$,(#30),$,$,$,.NOTDEFINED.);
#30=IFCPROPERTYSET('0H4H4H8Y8pCm000000000U',#6,'Pset_WallCommon',$,(#31));
#31=IFCPROPERTYSINGLEVALUE('FireRating',$,IFCLABEL('120/120/120'),$);
#32=IFCWALL('0H4H4H8Y8pCm000000000W',#6,'WALL 3',$,$,$,$,$,$);
#33=IFCRELCONTAINEDINSPATIALSTRUCTURE('0H4H4H8Y8pCm000000000X',#6,$,$,(#32),#15);
#34=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000Y',#6,$,$,(#32),#29);
#35=IFCWALLTYPE('0H4H4H8Y8pCm000000000Z',#6,'DEMO4',$,$,(#36),$,$,$,.NOTDEFINED.);
#36=IFCPROPERTYSET('0H4H4H8Y8pCm000000000a',#6,'Pset_WallCommon',$,(#37));
#37=IFCPROPERTYSINGLEVALUE('FireRating',$,IFCLABEL('FOOBAR'),$);
#38=IFCWALL('0H4H4H8Y8pCm000000000c',#6,'WALL 4',$,$,$,$,$,$);
#39=IFCRELCONTAINEDINSPATIALSTRUCTURE('0H4H4H8Y8pCm000000000d',#6,$,$,(#38),#15);
#40=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000e',#6,$,$,(#38),#35);
```

### `property/ifc2x3_material_with_custom_pset` (`IFC2X3`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-material_properties_are_supported_under_ifc2x3_via_extendedmaterialproperties.ifc`
```step
/* ORIGINAL */
#2=IFCMATERIAL('Concrete');
#3=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
#4=IFCEXTENDEDMATERIALPROPERTIES(#2,(#3),$,'Custom_Pset');
/* GENERATED */
#19=IFCMATERIAL('Concrete');
#20=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
#21=IFCEXTENDEDMATERIALPROPERTIES(#19,(#20),$,'Custom_Pset');
```

### `property/ifc2x3_material_without_pset` (`IFC2X3`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-material_properties_that_are_absent_fail_under_ifc2x3.ifc`
```step
/* ORIGINAL */
#2=IFCMATERIAL('Concrete');
/* GENERATED */
#19=IFCMATERIAL('Concrete');
```

### `property/ifc2x3_project_with_custom_pset` (`IFC2X3`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-project_properties_are_supported_under_ifc2x3_via_ifcobject.ifc`
```step
/* ORIGINAL */
#1=IFCPROJECT('1hqIFTRjfV6AWq_bMtnZwI',$,'P',$,$,$,$,$,$);
#2=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
#3=IFCPROPERTYSET('03z7JP9zr2w9rkiQlFGgOv',$,'Custom_Pset',$,(#2));
#4=IFCRELDEFINESBYPROPERTIES('0N9$lcz4H1lgXGBV5jUras',$,$,$,(#1),#3);
/* GENERATED */
#12=IFCPROJECT('0H4H4H8Y8pCm000000000C',#6,'P',$,$,$,$,(),#7);
#19=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
#20=IFCPROPERTYSET('0H4H4H8Y8pCm000000000K',#6,'Custom_Pset',$,(#19));
#21=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000L',#6,$,$,(#12),#20);
```

### `property/ifc2x3_project_without_pset` (`IFC2X3`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-project_properties_that_are_absent_fail_under_ifc2x3_via_ifcobject.ifc`
```step
/* ORIGINAL */
#1=IFCPROJECT('1hqIFTRjfV6AWq_bMtnZwI',$,'P',$,$,$,$,$,$);
/* GENERATED */
#12=IFCPROJECT('0H4H4H8Y8pCm000000000C',#6,'P',$,$,$,$,(),#7);
```

### `property/ifc4_material_with_custom_pset` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-material_properties_are_supported_under_ifc4_via_ifcmaterialproperties.ifc`
```step
/* ORIGINAL */
#2=IFCMATERIAL('Concrete',$,$);
#3=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
#4=IFCMATERIALPROPERTIES('Custom_Pset',$,(#3),#2);
/* GENERATED */
#19=IFCMATERIAL('Concrete',$,$);
#20=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
#21=IFCMATERIALPROPERTIES('Custom_Pset',$,(#20),#19);
```

### `property/ifc4_material_without_pset` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-material_properties_that_are_absent_fail_under_ifc4.ifc`
```step
/* ORIGINAL */
#2=IFCMATERIAL('Concrete',$,$);
/* GENERATED */
#19=IFCMATERIAL('Concrete',$,$);
```

### `property/ifc4_project_with_custom_pset` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-project_properties_are_supported_under_ifc4_via_ifccontext.ifc`
```step
/* ORIGINAL */
#1=IFCPROJECT('1hqIFTRjfV6AWq_bMtnZwI',$,'P',$,$,$,$,$,$);
#2=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
#3=IFCPROPERTYSET('2L4MWmten4V8zSRSFndPUu',$,'Custom_Pset',$,(#2));
#4=IFCRELDEFINESBYPROPERTIES('3MNYCUYuD3UQxvKNqSBUpZ',$,$,$,(#1),#3);
/* GENERATED */
#12=IFCPROJECT('0H4H4H8Y8pCm000000000C',#6,'P',$,$,$,$,$,#7);
#19=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
#20=IFCPROPERTYSET('0H4H4H8Y8pCm000000000K',#6,'Custom_Pset',$,(#19));
#21=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000L',#6,$,$,(#12),#20);
```

### `property/ifc4_project_without_pset` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-project_properties_that_are_absent_fail_under_ifc4_via_ifccontext.ifc`
```step
/* ORIGINAL */
#1=IFCPROJECT('1hqIFTRjfV6AWq_bMtnZwI',$,'P',$,$,$,$,$,$);
/* GENERATED */
#12=IFCPROJECT('0H4H4H8Y8pCm000000000C',#6,'P',$,$,$,$,$,#7);
```

### `property/wall_boolean_foo_false` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-booleans_must_be_specified_as_lowercase_strings_1_3.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCBOOLEAN(.F.),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCBOOLEAN(.F.),$);
```

### `property/wall_boolean_foo_true` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-a_property_set_to_true_will_pass_a_name_check.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCBOOLEAN(.T.),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCBOOLEAN(.T.),$);
```

### `property/wall_bounded_length_1000_3000_5000` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-any_matching_value_in_a_bounded_property_will_pass_4_4.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYBOUNDEDVALUE('Foo',$,IFCLENGTHMEASURE(5000.),IFCLENGTHMEASURE(1000.),$,IFCLENGTHMEASURE(3000.));
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYBOUNDEDVALUE('Foo',$,IFCLENGTHMEASURE(5000.),IFCLENGTHMEASURE(1000.),$,IFCLENGTHMEASURE(3000.));
```

### `property/wall_common_status_existing_demolish` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-no_matching_value_in_an_enumerated_property_will_fail_3_3.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Pset_WallCommon',$,(#11));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYENUMERATION('Status',(IFCLABEL('NEW'),IFCLABEL('EXISTING'),IFCLABEL('DEMOLISH'),IFCLABEL('TEMPORARY'),IFCLABEL('OTHER'),IFCLABEL('NOTKNOWN'),IFCLABEL('UNSET')),$);
#11=IFCPROPERTYENUMERATEDVALUE('Status',$,(IFCLABEL('EXISTING'),IFCLABEL('DEMOLISH')),#10);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Pset_WallCommon',$,(#24));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYENUMERATION('Status',(IFCLABEL('NEW'),IFCLABEL('EXISTING'),IFCLABEL('DEMOLISH'),IFCLABEL('TEMPORARY'),IFCLABEL('OTHER'),IFCLABEL('NOTKNOWN'),IFCLABEL('UNSET')),$);
#24=IFCPROPERTYENUMERATEDVALUE('Status',$,(IFCLABEL('EXISTING'),IFCLABEL('DEMOLISH')),#23);
```

### `property/wall_complex_quantity_mylength_42` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-complex_properties_are_not_supported_1_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCELEMENTQUANTITY('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPHYSICALCOMPLEXQUANTITY('Foo',$,(#11),'FurThickness',$,$);
#11=IFCQUANTITYLENGTH('MyLength',$,$,42.,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCQUANTITYLENGTH('MyLength',$,$,42.,$);
#22=IFCPHYSICALCOMPLEXQUANTITY('Foo',$,(#21),'FurThickness',$,$);
#23=IFCELEMENTQUANTITY('0H4H4H8Y8pCm000000000N',#6,'Foo_Bar',$,$,(#22));
#24=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000O',#6,$,$,(#19),#23);
```

### `property/wall_date_foo_2022_01_01` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-dates_are_treated_as_strings_1_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCDATE('2022-01-01'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCDATE('2022-01-01'),$);
```

### `property/wall_date_foo_with_tz` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-dates_are_treated_as_strings_2_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCDATE('2022-01-01+00:00'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCDATE('2022-01-01+00:00'),$);
```

### `property/wall_duration_foo_p0d` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-a_zero_duration_will_pass.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCDURATION('P0D'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCDURATION('P0D'),$);
```

### `property/wall_duration_foo_p2d` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-durations_are_treated_as_strings_1_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCDURATION('P2D'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCDURATION('P2D'),$);
```

### `property/wall_duration_foo_pt16h` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-durations_are_treated_as_strings_2_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCDURATION('PT16H'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCDURATION('PT16H'),$);
```

### `property/wall_identifier_255_chars` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-ids_does_not_handle_string_truncation_such_as_for_identifiers.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCIDENTIFIER('123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCIDENTIFIER('123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345'),$);
```

### `property/wall_inherits_type_prop_foo_bar` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-properties_can_be_inherited_from_the_type_1_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCWALLTYPE('16MocU_IDOF8_x3Iqllz0d',$,$,$,$,(#10),$,$,$,.ELEMENTEDWALL.);
#9=IFCRELDEFINESBYTYPE('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSET('0WTUhjMwvT39YBFH2pryoM',$,'Foo_Bar',$,(#11));
#11=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
/* GENERATED */
#19=IFCWALLTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,(#20),$,$,$,.ELEMENTEDWALL.);
#20=IFCPROPERTYSET('0H4H4H8Y8pCm000000000K',#6,'Foo_Bar',$,(#21));
#21=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
#22=IFCWALL('0H4H4H8Y8pCm000000000M',#6,$,$,$,$,$,$,$);
#24=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000O',#6,$,$,(#22),#19);
```

### `property/wall_integer_foo_42` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/invalid-integer_values_are_checked_using_type_casting_4_4.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCINTEGER(42),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCINTEGER(42),$);
```

### `property/wall_label_foo_1` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-a_number_specified_as_a_string_is_treated_as_a_string.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('1'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('1'),$);
```

### `property/wall_label_foo_bar` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-a_prohibited_facet_returns_the_opposite_of_a_required_facet.ifc`
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-all_matching_property_sets_must_satisfy_requirements_1_3.ifc`
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-specifying_a_value_performs_a_case_sensitive_match_1_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
```

### `property/wall_label_foo_bar_and_null_prop` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-a_name_check_will_match_any_property_with_any_string_value.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10,#11));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('AnotherProperty',$,$,$);
#11=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23,#24));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('AnotherProperty',$,$,$);
#24=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
```

### `property/wall_label_foo_baz` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-specifying_a_value_fails_against_different_values.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Baz'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Baz'),$);
```

### `property/wall_label_foo_empty` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-an_empty_string_is_considered_false_and_will_not_pass.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL(''),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL(''),$);
```

### `property/wall_label_foo_lowercase_bar` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-specifying_a_value_performs_a_case_sensitive_match_2_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('bar'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('bar'),$);
```

### `property/wall_label_foo_non_ascii` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-non_ascii_characters_are_treated_without_encoding.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('\X2\266B\X0\Don''t\X2\00C4\X0\rgerh\X2\00F4\X0\tel\X2\040A04350442\X0\'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('\X2\266B\X0\Don''t\X2\00C4\X0\rgerh\X2\00F4\X0\tel\X2\040A04350442\X0\'),$);
```

### `property/wall_length_foo_2000mm` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-unit_conversions_shall_take_place_to_ids_nominated_standard_units_2_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLENGTHMEASURE(2000.),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLENGTHMEASURE(2000.),$);
```

### `property/wall_length_foo_2mm` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-unit_conversions_shall_take_place_to_ids_nominated_standard_units_1_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLENGTHMEASURE(2.),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLENGTHMEASURE(2.),$);
```

### `property/wall_list_label_x_y` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-any_matching_value_in_a_list_property_will_pass_3_3.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYLISTVALUE('Foo',$,(IFCLABEL('X'),IFCLABEL('Y')),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYLISTVALUE('Foo',$,(IFCLABEL('X'),IFCLABEL('Y')),$);
```

### `property/wall_logical_foo_unknown` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-a_logical_unknown_is_considered_false_and_will_not_pass.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLOGICAL(.U.),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLOGICAL(.U.),$);
```

### `property/wall_mass_measure_foo_2` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-measures_are_used_to_specify_an_ifc_data_type_1_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCMASSMEASURE(2.),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCMASSMEASURE(2.),$);
```

### `property/wall_no_properties` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-elements_with_no_properties_always_fail.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
```

### `property/wall_overrides_type_prop_foo_bar` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-properties_can_be_overriden_by_an_occurrence_2_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCWALLTYPE('16MocU_IDOF8_x3Iqllz0d',$,$,$,$,(#10),$,$,$,.ELEMENTEDWALL.);
#9=IFCRELDEFINESBYTYPE('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSET('0WTUhjMwvT39YBFH2pryoM',$,'Foo_Bar',$,(#11));
#11=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Baz'),$);
#12=IFCPROPERTYSET('3b0AoFivPN6RDJO6UL_GfZ',$,'Foo_Bar',$,(#14));
#13=IFCRELDEFINESBYPROPERTIES('1UJX0DW6PGVvNXUEmD0sBq',$,$,$,(#7),#12);
#14=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
/* GENERATED */
#19=IFCWALLTYPE('0H4H4H8Y8pCm000000000J',#6,$,$,$,(#20),$,$,$,.ELEMENTEDWALL.);
#20=IFCPROPERTYSET('0H4H4H8Y8pCm000000000K',#6,'Foo_Bar',$,(#21));
#21=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Baz'),$);
#22=IFCWALL('0H4H4H8Y8pCm000000000M',#6,$,$,$,$,$,$,$);
#24=IFCRELDEFINESBYTYPE('0H4H4H8Y8pCm000000000O',#6,$,$,(#22),#19);
#25=IFCPROPERTYSET('0H4H4H8Y8pCm000000000P',#6,'Foo_Bar',$,(#27));
#26=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000Q',#6,$,$,(#22),#25);
#27=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
```

### `property/wall_prop_foobar_x` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-all_matching_properties_must_satisfy_requirements_1_3.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foobar',$,IFCLABEL('x'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foobar',$,IFCLABEL('x'),$);
```

### `property/wall_props_foobar_x_foobaz_x` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-all_matching_properties_must_satisfy_requirements_2_3.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10,#11));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foobar',$,IFCLABEL('x'),$);
#11=IFCPROPERTYSINGLEVALUE('Foobaz',$,IFCLABEL('x'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23,#24));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foobar',$,IFCLABEL('x'),$);
#24=IFCPROPERTYSINGLEVALUE('Foobaz',$,IFCLABEL('x'),$);
```

### `property/wall_props_foobar_x_foobaz_y` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-all_matching_properties_must_satisfy_requirements_3_3.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10,#11));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foobar',$,IFCLABEL('x'),$);
#11=IFCPROPERTYSINGLEVALUE('Foobaz',$,IFCLABEL('y'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23,#24));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foobar',$,IFCLABEL('x'),$);
#24=IFCPROPERTYSINGLEVALUE('Foobaz',$,IFCLABEL('y'),$);
```

### `property/wall_props_foobar_x_foobaz_z` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-if_multiple_properties_are_matched__all_values_must_satisfy_requirements_2_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10,#11));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foobar',$,IFCLABEL('x'),$);
#11=IFCPROPERTYSINGLEVALUE('Foobaz',$,IFCLABEL('z'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23,#24));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foobar',$,IFCLABEL('x'),$);
#24=IFCPROPERTYSINGLEVALUE('Foobaz',$,IFCLABEL('z'),$);
```

### `property/wall_pset_null_prop` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-properties_with_a_null_value_fail.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('AnotherProperty',$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('AnotherProperty',$,$,$);
```

### `property/wall_pset_without_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-elements_with_a_matching_pset_but_no_property_also_fail.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('AnotherProperty',$,IFCLABEL('AnotherValue'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('AnotherProperty',$,IFCLABEL('AnotherValue'),$);
```

### `property/wall_quantity_length_foo_42` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-quantities_must_also_match_the_appropriate_measure.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCELEMENTQUANTITY('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCQUANTITYLENGTH('Foo',$,$,42.,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCELEMENTQUANTITY('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCQUANTITYLENGTH('Foo',$,$,42.,$);
```

### `property/wall_real_foo_1234_5` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/invalid-only_specifically_formatted_numbers_are_allowed_2_4.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(1234.5),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(1234.5),$);
```

### `property/wall_real_foo_42` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-real_values_are_checked_using_type_casting_1_3.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(42.),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(42.),$);
```

### `property/wall_real_foo_42_3` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/invalid-only_specifically_formatted_numbers_are_allowed_1_4.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(42.3),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(42.3),$);
```

### `property/wall_reference_prop_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-reference_properties_are_treated_as_objects_and_not_supported.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYREFERENCEVALUE('Foo',$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#24));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#24=IFCPROPERTYREFERENCEVALUE('Foo',$,$,#23);
```

### `property/wall_table_x_1000` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-any_matching_value_in_a_table_property_will_pass_3_3.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYTABLEVALUE('Foo',$,(IFCLABEL('X')),(IFCLENGTHMEASURE(1000.)),$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYTABLEVALUE('Foo',$,(IFCLABEL('X')),(IFCLENGTHMEASURE(1000.)),$,$,$,$);
```

### `property/wall_time_measure_foo_2` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-measures_are_used_to_specify_an_ifc_data_type_2_2.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCTIMEMEASURE(2.),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCTIMEMEASURE(2.),$);
```

### `property/wall_two_psets_both_have_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/pass-all_matching_property_sets_must_satisfy_requirements_3_3.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
#11=IFCPROPERTYSET('1n81bO_6nGjgypJwWUVavJ',$,'Foo_Baz',$,(#13,#14));
#12=IFCRELDEFINESBYPROPERTIES('3b0AoFivPN6RDJO6UL_GfZ',$,$,$,(#7),#11);
#13=IFCPROPERTYSINGLEVALUE('AnotherProperty',$,IFCLABEL('AnotherValue'),$);
#14=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
#24=IFCPROPERTYSET('0H4H4H8Y8pCm000000000O',#6,'Foo_Baz',$,(#26,#27));
#25=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000P',#6,$,$,(#19),#24);
#26=IFCPROPERTYSINGLEVALUE('AnotherProperty',$,IFCLABEL('AnotherValue'),$);
#27=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
```

### `property/wall_two_psets_one_missing_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/property/fail-all_matching_property_sets_must_satisfy_requirements_2_3.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
#11=IFCPROPERTYSET('1n81bO_6nGjgypJwWUVavJ',$,'Foo_Baz',$,(#13));
#12=IFCRELDEFINESBYPROPERTIES('3b0AoFivPN6RDJO6UL_GfZ',$,$,$,(#7),#11);
#13=IFCPROPERTYSINGLEVALUE('AnotherProperty',$,IFCLABEL('AnotherValue'),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,$,$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCLABEL('Bar'),$);
#24=IFCPROPERTYSET('0H4H4H8Y8pCm000000000O',#6,'Foo_Baz',$,(#26));
#25=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000P',#6,$,$,(#19),#24);
#26=IFCPROPERTYSINGLEVALUE('AnotherProperty',$,IFCLABEL('AnotherValue'),$);
```

---
## Theme: `restriction`

### `restriction/refraction_index_0` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/restriction/fail-a_bound_can_be_exclusive_1_3.ifc`
```step
/* ORIGINAL */
#1=IFCSURFACESTYLEREFRACTION(0.,$);
/* GENERATED */
#19=IFCSURFACESTYLEREFRACTION(0.,$);
```

### `restriction/refraction_index_10` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/restriction/fail-a_bound_can_be_exclusive_3_3.ifc`
```step
/* ORIGINAL */
#1=IFCSURFACESTYLEREFRACTION(10.,$);
/* GENERATED */
#19=IFCSURFACESTYLEREFRACTION(10.,$);
```

### `restriction/refraction_index_100` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/restriction/fail-a_bound_can_be_inclusive_4_4.ifc`
```step
/* ORIGINAL */
#1=IFCSURFACESTYLEREFRACTION(100.,$);
/* GENERATED */
#19=IFCSURFACESTYLEREFRACTION(100.,$);
```

### `restriction/refraction_index_5` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/restriction/pass-a_bound_can_be_exclusive_2_3.ifc`
```step
/* ORIGINAL */
#1=IFCSURFACESTYLEREFRACTION(5.,$);
/* GENERATED */
#19=IFCSURFACESTYLEREFRACTION(5.,$);
```

### `restriction/wall_name_a` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/restriction/fail-max_and_min_length_checks_can_be_used_1_3.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'A',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'A',$,$,$,$,$,$);
```

### `restriction/wall_name_a5` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/restriction/fail-regex_patterns_can_be_used_3_3.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'A5',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'A5',$,$,$,$,$,$);
```

### `restriction/wall_name_ab` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/restriction/pass-length_checks_can_be_used_2_2.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'AB',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'AB',$,$,$,$,$,$);
```

### `restriction/wall_name_abc` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/restriction/fail-length_checks_can_be_used_1_2.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'ABC',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'ABC',$,$,$,$,$,$);
```

### `restriction/wall_name_abcd` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/restriction/fail-max_and_min_length_checks_can_be_used_4_3.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'ABCD',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'ABCD',$,$,$,$,$,$);
```

### `restriction/wall_name_baz` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/restriction/fail-an_enumeration_matches_case_sensitively_3_3.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'Baz',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Baz',$,$,$,$,$,$);
```

### `restriction/wall_name_uppercase_bar` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/restriction/fail-an_enumeration_matches_case_sensitively_4_3.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'BAR',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'BAR',$,$,$,$,$,$);
```

### `restriction/wall_name_wt01` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/restriction/pass-regex_patterns_can_be_used_1_3.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'WT01',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'WT01',$,$,$,$,$,$);
```

### `restriction/wall_name_xy99` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/restriction/fail-regex_patterns_work_in_OR_3_3.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'XY99',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'XY99',$,$,$,$,$,$);
```

---
## Theme: `shared`

### `shared/refraction_index_42` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-numeric_values_are_checked_using_type_casting_1_4.ifc`
```step
/* ORIGINAL */
#1=IFCSURFACESTYLEREFRACTION(42.,$);
/* GENERATED */
#19=IFCSURFACESTYLEREFRACTION(42.,$);
```

### `shared/wall_minimal` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/fail-attributes_with_null_values_always_fail.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,$,$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',#6,$,$,$,$,$,$,$);
```

### `shared/wall_name_bar` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-value_restrictions_may_be_used_2_3.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'Bar',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Bar',$,$,$,$,$,$);
```

### `shared/wall_name_foo` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/attribute/pass-name_restrictions_will_match_any_result_2_3.ifc`
```step
/* ORIGINAL */
#1=IFCWALL('1hqIFTRjfV6AWq_bMtnZwI',$,'Foo',$,$,$,$,$,$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Foo',$,$,$,$,$,$);
```

---
## Theme: `tolerance`

### `tolerance/real_neg_1e_7` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_range_greater_than_zero_inclusive.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.0000001),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.0000001),$);
```

### `tolerance/real_neg_high_at_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_negative_high_number_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-1000001.0000010000),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-1000001.0000010000),$);
```

### `tolerance/real_neg_high_at_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_negative_high_number_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-999998.999999),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-999998.999999),$);
```

### `tolerance/real_neg_high_outside_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_negative_high_number_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-1000001.0000011),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-1000001.0000011),$);
```

### `tolerance/real_neg_high_outside_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_negative_high_number_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-999998.9999989),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-999998.9999989),$);
```

### `tolerance/real_neg_low_at_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_negative_low_number_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.0000011000001),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.0000011000001),$);
```

### `tolerance/real_neg_low_at_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_negative_low_number_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.0000009000001),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.0000009000001),$);
```

### `tolerance/real_neg_low_outside_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_negative_low_number_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.00000110000011),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.00000110000011),$);
```

### `tolerance/real_neg_low_outside_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_negative_low_number_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.00000090000011),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.00000090000011),$);
```

### `tolerance/real_neg_one_at_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_negative_one_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-1.0000020000),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-1.0000020000),$);
```

### `tolerance/real_neg_one_at_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_negative_one_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.999998),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.999998),$);
```

### `tolerance/real_neg_one_outside_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_negative_one_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-1.00000200001),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-1.00000200001),$);
```

### `tolerance/real_neg_one_outside_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_negative_one_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.9999979),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.9999979),$);
```

### `tolerance/real_one_at_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_one_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.999998),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.999998),$);
```

### `tolerance/real_one_at_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_one_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(1.000002),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(1.000002),$);
```

### `tolerance/real_one_outside_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_one_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.9999979),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.9999979),$);
```

### `tolerance/real_one_outside_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_one_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(1.0000021),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(1.0000021),$);
```

### `tolerance/real_pos_1e_7` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_range_greater_than_zero_exclusive.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.0000001),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.0000001),$);
```

### `tolerance/real_pos_1e_8` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_range_lower_than_zero_inclusive.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.00000001),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.00000001),$);
```

### `tolerance/real_pos_high_at_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_positive_high_number_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(99999.899999),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(99999.899999),$);
```

### `tolerance/real_pos_high_at_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_positive_high_number_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(100000.100001),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(100000.100001),$);
```

### `tolerance/real_pos_high_outside_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_positive_high_number_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(99999.8999989),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(99999.8999989),$);
```

### `tolerance/real_pos_high_outside_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_positive_high_number_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(100000.1000011),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(100000.1000011),$);
```

### `tolerance/real_pos_low_at_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_positive_low_number_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.0000009000001),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.0000009000001),$);
```

### `tolerance/real_pos_low_at_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_positive_low_number_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.0000011000001),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.0000011000001),$);
```

### `tolerance/real_pos_low_outside_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_positive_low_number_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.00000090000011),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.00000090000011),$);
```

### `tolerance/real_pos_low_outside_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_positive_low_number_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.00000110000011),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.00000110000011),$);
```

### `tolerance/real_zero_at_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_zero_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.000001),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.000001),$);
```

### `tolerance/real_zero_at_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/pass-comparison_tolerance_for_floating_point_zero_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.000001),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.000001),$);
```

### `tolerance/real_zero_exact` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_range_greater_than_zero_exclusive.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.000000),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.000000),$);
```

### `tolerance/real_zero_outside_lower` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_zero_lower_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.0000011),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(-0.0000011),$);
```

### `tolerance/real_zero_outside_upper` (`IFC4`)
- Legacy: `Documentation/ImplementersDocumentation/TestCases/tolerance/fail-comparison_tolerance_for_floating_point_zero_upper_bound.ifc`
```step
/* ORIGINAL */
#7=IFCWALL('2nJrDaLQfJ1QPhdJR0o97J',$,$,$,$,$,$,$,$);
#8=IFCPROPERTYSET('16MocU_IDOF8_x3Iqllz0d',$,'Foo_Bar',$,(#10));
#9=IFCRELDEFINESBYPROPERTIES('1xdwj8qGXK4hzoNbvMdXJW',$,$,$,(#7),#8);
#10=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.0000011),$);
/* GENERATED */
#19=IFCWALL('0H4H4H8Y8pCm000000000J',#6,'Test Wall',$,$,$,$,$,$);
#21=IFCPROPERTYSET('0H4H4H8Y8pCm000000000L',#6,'Foo_Bar',$,(#23));
#22=IFCRELDEFINESBYPROPERTIES('0H4H4H8Y8pCm000000000M',#6,$,$,(#19),#21);
#23=IFCPROPERTYSINGLEVALUE('Foo',$,IFCREAL(0.0000011),$);
```

