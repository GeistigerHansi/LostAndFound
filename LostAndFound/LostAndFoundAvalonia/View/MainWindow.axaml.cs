using Avalonia.Controls;
using LostAndFound.Avalonia.ViewModel;

namespace LostAndFound.Avalonia.View
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        protected override void OnOpened(System.EventArgs e)
        {
            base.OnOpened(e);
            // Pass window reference so dialogs have an owner
            if (DataContext is MainViewModel vm)
                vm.OwnerWindow = this;
        }
    }
}
