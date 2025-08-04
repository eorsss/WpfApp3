using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string path = AppDomain.CurrentDomain.BaseDirectory + "Users\\" + "users.json";
        JsonModel jsonModel = new JsonModel();
        public MainWindow()
        {
            InitializeComponent();

            Init();
        }

        private void Init()
        {
            jsonModel.ReadFileJson(path);

            AddToTheList();
        }

        private void addNew_Click(object sender, RoutedEventArgs e)
        {
            FUNC_ADD();
        }

        public void AddToTheList()
        {
            listBoxMain.Items.Clear();

            foreach (var item in jsonModel.Models)
            {
                UserUC userUc = new UserUC();
                userUc.txtId.Text = item.Id.ToString();
                userUc.txtName.Text = item.Name.ToString();
                userUc.txtCity.Text = item.City.ToString();
                userUc.txtCountry.Text = item.Country.ToString();
                userUc.txtDescription.Text = item.Description.ToString();

                listBoxMain.Items.Add(userUc);
            }
        }

        private void update_Click(object sender, RoutedEventArgs e)
        {
            FUNC_UPDATE();
        }

        private void delete_Click(object sender, RoutedEventArgs e)
        {
            FUNC_DELETE();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        UserUC selectedUc;
        private void listBoxMain_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedUc = (UserUC)listBoxMain.SelectedItem;
        }

        public void FUNC_ADD()
        {
            if (selectedUc == null)
            {
                AddNewModelPage.mainPage = this;
                AddNewModelPage addNewModelPage = new AddNewModelPage(jsonModel, path, new UserUC());
                addNewModelPage.ShowDialog();
            }
            else
            {
                AddNewModelPage.mainPage = this;
                AddNewModelPage addNewModelPage = new AddNewModelPage(jsonModel, path, selectedUc);
                addNewModelPage.ShowDialog();

                AddToTheList();
            }
        }

        public void FUNC_UPDATE()
        {
            AddNewModelPage.mainPage = this;
            AddNewModelPage addNewModelPage = new AddNewModelPage(jsonModel, path, selectedUc);
            addNewModelPage.ShowDialog();
        }
        public void FUNC_DELETE() 
        {
            if (selectedUc == null)
            {
                return;
            }
            else
            {
                var model = jsonModel.Models.Where(x => x.Id == Convert.ToInt32(selectedUc.txtId.Text.ToString())).Select(x => x).FirstOrDefault();

                if (model != null)
                {
                    jsonModel.Models.Remove(model);

                    jsonModel.WriteFileJson(path, jsonModel);
                    AddToTheList();
                }
            }
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.A)
            {
                FUNC_ADD();
            }
            else if (e.Key == Key.D)
            {
                FUNC_DELETE();
            }
            else if (e.Key == Key.U)
            {
                FUNC_UPDATE();
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.N) 
            {
                //MessageBox.Show("CTRL + N BASILDI");
            }
        }
    }
}
