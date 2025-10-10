namespace Demo.Presentation.ViewModels.Identity
{
    public class RoleViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; } // Admin, Editor, User
        public IList<UserRoleViewModel> Users { get; set; } = new List<UserRoleViewModel>();
        public RoleViewModel()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}
