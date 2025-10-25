using Criticografo_movil.View_Models;

namespace Criticografo_movil
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void RadioButton_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if(sender is RadioButton rb && e.Value)
            {
                
            }
        }
    }

}
