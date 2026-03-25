namespace Grade_Tracker_1
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void saveGrade(object? sender, EventArgs e)
        {
            string course = courseName.Text;
            string assignment = assignmentName.Text;
            string pointsEarnedText = pointsEarnedEntry.Text;
            string maxPointsText = maxPointsEntry.Text;
            string category = assignmentCategory.Text;

            // Check empty
            if (string.IsNullOrWhiteSpace(course) ||
                string.IsNullOrWhiteSpace(assignment) ||
                string.IsNullOrWhiteSpace(pointsEarnedText) ||
                string.IsNullOrWhiteSpace(maxPointsText) ||
                string.IsNullOrWhiteSpace(category))
            {
                await DisplayAlertAsync("Error", "All fields must be filled in.", "OK");
                return;
            }

            // Validate numbers
            if (!double.TryParse(pointsEarnedText, out double pointsEarned) ||
                !double.TryParse(maxPointsText, out double maxPoints))
            {
                await DisplayAlertAsync("Error", "Points must be valid numbers.", "OK");
                return;
            }

            // Logical validation (important for later math)
            if (maxPoints <= 0 || pointsEarned < 0 || pointsEarned > maxPoints)
            {
                await DisplayAlertAsync("Error", "Points must be between 0 and max points.", "OK");
                return;
            }

            try
            {
                string filepath = Path.Combine(FileSystem.AppDataDirectory, "grades1.csv");

                await addGrade(course, assignment, pointsEarned, maxPoints, category, filepath);

                await DisplayAlertAsync("Success", "Grade saved.", "OK");

                // Clear
                courseName.Text = "";
                assignmentName.Text = "";
                pointsEarnedEntry.Text = "";
                maxPointsEntry.Text = "";
                assignmentCategory.Text = "";
            }
            catch
            {
                await DisplayAlertAsync("Error", "Failed to save grade.", "OK");
            }
        }
        public static async Task addGrade(string course, string assignmentName, double pointsEarned, double maxPoints, string category, string filepath)
        {
            try
            {
                using StreamWriter file = new StreamWriter(filepath, true);

                await file.WriteLineAsync($"{course},{assignmentName},{pointsEarned},{maxPoints},{category}");
            }
            catch
            {
                throw new ApplicationException("Uh Oh! Something went wrong with saving that Grade");
            }
        }

        private async void saveWeight(object? sender, EventArgs e)
        {
            string course = courseEntry.Text;
            string category = categoryEntry.Text;
            string weightValue = weightEntry.Text;

            if (string.IsNullOrWhiteSpace(course) ||
                string.IsNullOrWhiteSpace(category) ||
                string.IsNullOrWhiteSpace(weightValue))
            {
                await DisplayAlertAsync("Error", "All fields required", "OK");
                return;
            }

            if (!double.TryParse(weightValue, out double _))
            {
                await DisplayAlertAsync("Error", "Weight must be a number", "OK");
                return;
            }

            try
            {
                string filepath = Path.Combine(FileSystem.AppDataDirectory, "weights.csv");

                await addWeight(course, category, weightValue, filepath);

                await DisplayAlertAsync("Success", "Weight saved", "OK");

                courseEntry.Text = "";
                categoryEntry.Text = "";
                weightEntry.Text = "";
            }
            catch
            {
                await DisplayAlertAsync("Error", "Failed to save weight", "OK");
            }
        }

        public static async Task addWeight(string course, string category, string weight, string filepath)
        {
            try
            {
                // checks if file exists and either creates or updates
                using StreamWriter file = new StreamWriter(filepath, true);
                await file.WriteLineAsync($"{course},{category},{weight}");
            }
            catch
            {
                throw new ApplicationException("Uh Oh! Something went wrong with saving that Weight");
            }
        }

        private async void jumpView(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(GradeVisualization));
        }
    }
}
