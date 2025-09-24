using System.Data;
using System.Text.RegularExpressions;

namespace LaundryService.Models.LoginRegister
{
    public class GroupRoleViewModel
    {
        public int GroupId { get; set; }
        public List<int> SelectedRoleIds { get; set; }
        public List<Groups> AllGroups  { get; set; }
        public List<Roles> AllRoles { get; set; }
    }
}
