using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonthCalendar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            monthCalendar1.CalendarDimensions = new Size(2, 2);
            monthCalendar1.ShowWeekNumbers = true;
            monthCalendar1.ShowToday = true;
            monthCalendar1.ShowTodayCircle = true;
            monthCalendar1.MaxSelectionCount = 14;
            monthCalendar1.FirstDayOfWeek = Day.Monday;
            monthCalendar1.AnnuallyBoldedDates = new DateTime[] { new DateTime(DateTime.Now.Year, 4, 23), new DateTime(DateTime.Now.Year, 10, 29) };
            monthCalendar1.BoldedDates = new DateTime[] { DateTime.Today.AddDays(7) };
        }

        private void monthCalendar1_DateSelected(object sender, DateRangeEventArgs e)
        {
            label1.Text = "Seçilen başlangıç: " + e.Start.ToLongDateString() + "\nSeçilen bitiş: " + e.End.ToLongDateString();
        }
    }
}
