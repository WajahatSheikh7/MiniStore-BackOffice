using App.Core.Services;
using App.WindowsApp.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace App.WindowsApp.Forms
{
    public partial class Mainform : Form
    {
     





        private Button? _activeNavButton;
        private readonly Color NavNormalBack = Color.FromArgb(244, 244, 246);
        private readonly Color NavActiveBack = Color.FromArgb(153, 153, 161);

        private readonly Color NavNormalFore = Color.Black;
        private readonly Color NavActiveFore = Color.Black;


        InMemoryProductService _productService = new InMemoryProductService();

        private readonly Dictionary<Type, UserControl> _views = new Dictionary<Type, UserControl>();

        public Mainform()
        {
            InitializeComponent();
        }
        private void SetActiveNavButton(Button btn)
        {
            if (btn == null) return;


            if (_activeNavButton != null)
            {
                _activeNavButton.BackColor = NavNormalBack;
                _activeNavButton.ForeColor = NavNormalFore;

                _activeNavButton.Font = new Font(_activeNavButton.Font, FontStyle.Regular);
            }
            //set  new active
            _activeNavButton = btn;
            _activeNavButton.BackColor = NavActiveBack;
            _activeNavButton.ForeColor = NavActiveFore;
            _activeNavButton.Font = new Font(_activeNavButton.Font, FontStyle.Bold);
        }

        private void ShowView<T>(Func<T> factory) where T : UserControl
        {
            var key = typeof(T);
            if (!_views.TryGetValue(key, out var view))
            {
                view = factory();
                _views[key] = view;
                view.Dock = DockStyle.Fill;
            }
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(view);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Mainform_Load(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel2_Click(object sender, EventArgs e)
        {

        }

        private void statusStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowView(() => new DashboardView());
           
         //pnlContent.Controls.Clear();
         // pnlContent.Controls.Add(new DashboardView());
            SetActiveNavButton(btnDashboard);


        }


        private void btnProducts_Click(object sender, EventArgs e)
        {
            ShowView(() =>new ProductsView(_productService));
            SetActiveNavButton(btnProducts);
            //pnlContent.Controls.Clear();
            //pnlContent.Controls.Add(new ProductsView());

            
       
        }
        
        
    }
}
