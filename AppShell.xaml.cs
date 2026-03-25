namespace Grade_Tracker_1
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(GradeVisualization), typeof(GradeVisualization));
        }
    }
}
