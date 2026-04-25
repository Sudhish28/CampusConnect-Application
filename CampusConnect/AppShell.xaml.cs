namespace CampusConnect;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("AddTaskPage", typeof(Views.AddTaskPage));
        Routing.RegisterRoute("EditTaskPage", typeof(Views.EditTaskPage));
        Routing.RegisterRoute("RegisterPage", typeof(Views.RegisterPage));
    }
}