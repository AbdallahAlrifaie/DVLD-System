using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.People
{
    public partial class frmFindPerson : Form
    {

        // تعريف الـ delegate: أي دالة تستقبل (sender, int) ولا ترجع شيئاً
        public delegate void DataBackEventHandler(object sender, int personID);

        // الحدث الذي سيشترك فيه الفورم الآخر
        public event DataBackEventHandler DataBack;

        public frmFindPerson()
        {
            InitializeComponent();
        }

        private void frmFindPerson_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();

            // إرسال الـ ID بعد نجاح الحفظ
            DataBack?.Invoke(this, ctrlPersonInfoWithFilterCard1.PersonID);
        }
    }
}
