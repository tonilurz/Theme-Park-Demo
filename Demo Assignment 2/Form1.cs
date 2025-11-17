namespace Demo_Assignment_2
{
    public partial class ThemePark : Form
    {
        int m_ticket = 10;
        //Start Sim with 0

        int m_totalCashOnHand = 0;

        public ThemePark()
        {
            InitializeComponent();
        }

        private void BuyTicket_Click(object sender, EventArgs e)
        {
            // We can say tickets are $10
            //Every time someone buys a ticket our label of cas should increase by the ticket price
            // increase ticket price
            //Buy A ticker
            m_totalCashOnHand = m_totalCashOnHand + m_ticket;
            // let's display the ticket cash on hand variable  in the label
            LabelTotalCash.Text = m_totalCashOnHand.ToString();
        }
    }
}
