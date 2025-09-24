namespace LaundryserviceAPI.Models
{
    public class GroupRoleViewModel
    {
        public int GroupId { get; set; }
        public List<int> SelectedRoleIds { get; set; }
        public List<Groups> AllGroups { get; set; }
        public List<Roles> AllRoles { get; set; }
    }
}
