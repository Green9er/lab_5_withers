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
            radOneRoll.Checked= true;

            this.Name +=" Hayden Withers";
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
            nudNumber.Value = 0;
            lblPass.Text = "";
            lblFail.Text = "";
            lblAverage.Text = "";
            lstMarks.Items.Clear();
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
                    name = "snake eyes";
                    break;

                case 3:
                    name = "litte joe";
                    break;

                case 5:
                    name = "fever";
                    break;

                case 7:
                    name = "most common";
                    break;

                case 9:
                    name = "center field";
                    break;

                case 11:
                    name = "yo-leven";
                    break;

                case 12:
                    name = "boxcars";
                    break;

            }
            return name;

        }


        private void btnSwapNumbers_Click(object sender, EventArgs e)
        {
            //call ftn DataPresent twice sending string returning boolean

            //if data present in both labels, call SwapData sending both strings

            //put data back into labels

            //if data not present in either label display error msg
        }

        /* Name: DataPresent
        * Sent: string
        * Return: bool (true if data, false if not) 
        * See if string is empty or not*/


        /* Name: SwapData
        * Sent: 2 strings
        * Return: none 
        * Swaps the memory locations of two strings*/

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            //declare variables and array

            //check if seed value

            //fill array using random number

            //call CalcStats sending and returning data

            //display data sent back in labels - average, pass and fail
            // Format average always showing 2 decimal places 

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

        /* Name: CalcStats
        * Sent: array and 2 integers
        * Return: average (double) 
        * Run a foreach loop through the array.
        * Passmark is 60%
        * Calculate average and count how many marks pass and fail
        * The pass and fail values must also get returned for display*/
    }
}
