using proekt_it.Models;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace proekt_it.ViewModels
{
    public class EnrollmentEditViewModel
    {
        public int EnrollmentID { get; set; }

        [Display(Name = "Section")]
        public int SectionID { get; set; }

        [Display(Name = "Student")]
        public int StudentID { get; set; }
        //bidejki mozhe da nema ocenka prvichno
        public Grade? Grade { get; set; }

        public SelectList SectionList { get; set; }
        public SelectList StudentList { get; set; }
    }
}