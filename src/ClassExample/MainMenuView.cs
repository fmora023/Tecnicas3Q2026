using ClassExampleController;

namespace ClassExample
{
    /// <summary>
    /// Main Menu View.
    /// </summary>
    /// <seealso cref="System.Windows.Forms.Form" />
    public partial class MainMenuView : Form
    {
        private InformationService InformationService { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MainMenuView"/> class.
        /// </summary>
        /// <param name="informationService">The information service.</param>
        public MainMenuView(InformationService informationService)
        {
            this.InformationService = informationService;
            InitializeComponent();
            this.InitializeMessages();
        }

        private void InitializeMessages()
        {
            if (this.InformationService.CurrentUser != null)
            {
                this.LblWelcome.Text = $"Welcome, {this.InformationService.CurrentUser.Username}!";
                this.LblInfo.Text = $"{this.InformationService.CurrentUser.Name} {Environment.NewLine}" +
                    $"{this.InformationService.CurrentUser.LastName}, {Environment.NewLine}" +
                    $"{this.InformationService.CurrentUser.Number} {Environment.NewLine}";


                this.GetNotifications();
            }
        }

        private void GetNotifications()
        {
            //currentUser.getDAte()
            this.LstViewNotifications.Items.Clear();
            this.LstViewNotifications.Columns.Clear();
            this.LstViewNotifications.Columns.Add("Notifications");
            this.LstViewNotifications.Columns[0].Width = this.LstViewNotifications.Width;

            var notifications = this.InformationService.GetUserNotifications();

            foreach (var notification in notifications)
            {
                this.LstViewNotifications.Items.Add(new ListViewItem(notification));
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            var searchController = new SearchController(this.InformationService);
            var searchView = new SearchView(searchController);
            searchView.Show();
        }
    }
}
