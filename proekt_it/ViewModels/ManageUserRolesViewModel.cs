using System.Collections.Generic;
using System.Web.Mvc;

namespace proekt_it.ViewModels
{
    public class ManageUserRolesViewModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public List<RoleViewModel> Roles { get; set; }

        //mozhe da se null
        public int? StudentId { get; set; }
        public int? InstructorId { get; set; }

        public SelectList StudentList { get; set; }
        public SelectList InstructorList { get; set; }
    }

    public class RoleViewModel
    {
        public string RoleName { get; set; }
        public bool IsSelected { get; set; }
    }
}