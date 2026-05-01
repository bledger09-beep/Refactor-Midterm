using System;
using System.Windows.Forms;

/*Unit testing is the process of testing small parts of a program, usually one method or class at a time,
 * to make sure each part works correctly. Unit testing is helpful because it lets developers find mistakes
 * early before the entire program is finished. It also makes the program easier to update because you can
 * quickly check whether new changes broke old code. Another benefit is that unit tests document how a 
 * method is supposed to behave.*/


namespace ATM
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}