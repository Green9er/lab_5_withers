namespace Lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        /* Name: Hayden withers
         * Date: December 14th
         * This program rolls one dice or calculates mark stats.
         * Link to your repo in GitHub: https://github.com/Green9er/lab_5_withers.git 
         * */

        //class-level random object
        Random rand = new Random();

        private void Form1_Load(object sender, EventArgs e)
        {
            radOneRoll.Checked = true;

            this.Text += " Hayden Withers";
        } // end form load

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearOneRoll();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            clearStats();

        }

        private void btnRollDice_Click(object sender, EventArgs e)
        {
            int dice1, dice2;

            dice1 = RollDice();
            dice2 = RollDice();

            lblDice1.Text = dice1.ToString();
            lblDice2.Text = dice2.ToString();

            lblRollName.Text = getName(dice1 + dice2);


            //call ftn RollDice, placing returned number into integers

            //place integers into labels

            // call ftn GetName sending total and returning name

            //display name in label

        }

        /* Name: ClearOneRoll
        *  Sent: nothing
        *  Return: nothing
        *  Clear the labels */
        private void clearOneRoll()
        {
            lblDice1.Text = "";
            lblDice2.Text = "";
            lblRollName.Text = "";
        }

        /* Name: ClearStats
        *  Sent: nothing
        *  Return: nothing
        *  Reset nud to minimum value, chkbox unselected, 
        *  clear labels and listbox */
        private void clearStats()
        {
            nudNumber.Value = nudNumber.Minimum;
            lblPass.Text = "";
            lblFail.Text = "";
            lblAverage.Text = "";
            lstMarks.Items.Clear();
            chkSeed.Checked = false;
        }



        /* Name: RollDice
        * Sent: nothing
        * Return: integer (1-6)
        * Simulates rolling one dice */
        private int RollDice()
        {
            int dice = rand.Next(1, 7);
            return dice;
        }

        /* Name: GetName
        * Sent: 1 integer (total of dice1 and dice2) 
        * Return: string (name associated with total) 
        * Finds the name of dice roll based on total.
        * Use a switch statement with one return only
        * Names: 2 = Snake Eyes
        *        3 = Litle Joe
        *        5 = Fever
        *        7 = Most Common
        *        9 = Center Field
        *        11 = Yo-leven
        *        12 = Boxcars
        * Anything else = No special name*/
        private string getName(int Total)
        {
            string name = "";

            switch (Total)
            {
                case 2:
                    name = "Snake Eyes";
                    break;

                case 3:
                    name = "Litte Joe";
                    break;

                case 5:
                    name = "Fever";
                    break;

                case 7:
                    name = "Most Common";
                    break;

                case 9:
                    name = "Center Field";
                    break;

                case 11:
                    name = "Yo-leven";
                    break;

                case 12:
                    name = "Boxcars";
                    break;

                default:
                    name = "No special name";
                    break;
            }
            return name;

        }


        private void btnSwapNumbers_Click(object sender, EventArgs e)
        {
            if (DataPresent(lblDice1.Text) && DataPresent(lblDice2.Text))
            {
                string swap1 = lblDice1.Text;
                string swap2 = lblDice2.Text;

                SwapData(ref swap1, ref swap2);

                lblDice1.Text = swap1;
                lblDice2.Text = swap2;
            }
            else
            {
                MessageBox.Show("Roll the dice", "Data missing");
            }
            //call ftn DataPresent twice sending string returning boolean

            //if data present in both labels, call SwapData sending both strings

            //put data back into labels

            //if data not present in either label display error msg
        }

        /* Name: DataPresent
        * Sent: string
        * Return: bool (true if data, false if not) 
        * See if string is empty or not*/
        private bool DataPresent(string text)
        {
            bool dataPresent;

            if (text == "" || text == null)
            {
                dataPresent = false;
            }
            else
            {
                dataPresent = true;
            }
            return dataPresent;
        }

        /* Name: SwapData
        * Sent: 2 strings
        * Return: none 
        * Swaps the memory locations of two strings*/
        private void SwapData(ref string swap1, ref string swap2)
        {
            string temp = swap1;
            swap1 = swap2;
            swap2 = temp;
        }
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int size = (int)nudNumber.Value;
            int[] marks = new int[size];

            if (chkSeed.Checked == true)
            {
                rand = new Random(1000);
            }

            lstMarks.Items.Clear();

            int i = 0;
            while (i < marks.Length)
            {
                marks[i] = rand.Next(40, 101);
                lstMarks.Items.Add(marks[i]);
                i++;
            }

            int pass=0;
            int fail=0;

            double average = CalcStats(marks, ref pass, ref fail);

            lblAverage.Text = average.ToString("F2");
            lblPass.Text = pass.ToString();
            lblFail.Text = fail.ToString();

        } // end Generate click

        private void radOneRoll_CheckedChanged(object sender, EventArgs e)
        {
            if (radOneRoll.Checked == true)
            {
                grpMarkStats.Visible = false;
                grpOneRoll.Visible = true;
                clearOneRoll();
            }
            else
            {
                grpMarkStats.Visible = true;
                grpOneRoll.Visible = false;
                clearStats();
            }
        }

        private void chkSeed_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSeed.Checked == true)
            {
                DialogResult result = MessageBox.Show("Are you sure you want a seed value?", "Confirm Seed Value", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    chkSeed.Checked = false;
                }
            }
        }


        /* Name: CalcStats
        * Sent: array and 2 integers
        * Return: average (double) 
        * Run a foreach loop through the array.
        * Passmark is 60%
        * Calculate average and count how many marks pass and fail
        * The pass and fail values must also get returned for display*/
        private double CalcStats(int[] marks, ref int pass, ref int fail)
        {
            double sum = 0;
            pass=0;
            fail=0;

            foreach (int mark in marks)
            {
                sum += mark;

                if (mark >= 60)
                {
                    pass++;
                }
                else
                {
                    fail++;
                }
            }
            double average = 0;
            if (marks.Length > 0)
            {
                average = sum / marks.Length;
            }
            return average;
        }
    }
}
