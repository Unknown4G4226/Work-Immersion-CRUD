using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class learners
    {
        [Key]
        public int le_id { get; set; }
        public int le_deparment_id { get; set; }
        [ForeignKey("le_deparment_id")]
        public department department { get; set; }
        public int le_grade_level_id { get; set; }
        [ForeignKey("le_grade_level_id")]
        public grade_level gradelevel { get; set; }
        public int le_section_id { get; set; }
        [ForeignKey("le_section_id")]
        public section section { get; set; }
        public int le_religion_id { get; set; }
        [ForeignKey("le_religion_id")]
        public religion religion { get; set; }
        public int le_nationality_id { get; set; }
        [ForeignKey("le_nationality_id")]
        public nationality nationality { get; set; }
        public int le_parent_id { get; set; }
        [ForeignKey("le_parent_id")]
        public parents parents { get; set; }
        [Required]
        public string le_name { get; set; }
        [Required]
        public string le_contact { get; set; }
        [Required]
        public string le_address { get; set; }
        [Required]
        public string le_place_of_birth { get; set; }
        [Required]
        public DateTime le_date_of_birth { get; set; }
        [Required]
        public int le_num_children_fam_boys { get; set; }
        [Required]
        public int le_num_children_fam_girls { get; set; }
        public int le_home_challenges_id { get; set; }
        [ForeignKey("le_home_challenges_id")]
        public home_challenges homechallenges { get; set; }
        public int le_challenges_id { get; set; }
        [ForeignKey("le_challenges_id")]
        public challenges challenges { get; set; }
        public int le_economic_status_id { get; set; }
        [ForeignKey("le_economic_status_id")]
        public economic_status economicstatus { get; set; }
        public int le_language_use_id { get; set; }
        [ForeignKey("le_language_use_id")]
        public language_use_home languageusehome { get; set; }
        public int le_status_id { get; set; }
        [ForeignKey("le_status_id")]
        public health_status healthstatus { get; set; }
        public int le_health_exam_id { get; set; }
        [ForeignKey("le_health_exam_id")]
        public health_exam healthexam { get; set; }
        public int le_diseases_sickness_since_birth_id { get; set; }
        [ForeignKey("le_diseases_sickness_since_birth_id")]
        public diseases_sickness_since_birth diseasessicknesssincebirth { get; set; }
        public int le_immunization_test_id { get; set; }
        [ForeignKey("le_immunization_test_id")]
        public immunization_test immunizationtest { get; set; }
        public int le_operation_undergone_id { get; set; }
        [ForeignKey("le_operation_undergone_id")]
        public operation_undergone operationundergone { get; set; }
        public int le_physical_defects_id { get; set; }
        [ForeignKey("le_physical_defects_id")]
        public physical_defects physicaldefects { get; set; }
        public int le_scholastic_achievement_id { get; set; }
        [ForeignKey("le_scholastic_achievement_id")]
        public scholastic_achievement scholasticachievement { get; set; }
        
    }
}
