using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFD_Project
{
    public class Character{

        private string _strChname;
        private int _intHealth = 10;


        //propiedad pública
        public string Chname
        {
            get { return _strChname; }
            set { _strChname = value; }
        }

        public int Health
        {
            get { return _intHealth; }
            set { _intHealth = value; }
        }

        public void getDamage(int hit)
        {
            Health -= hit;
            if(Health == 0)
            {
                isDead(true);
            }
        }

        public void isDead(bool died)
        {
            if (Chname == "Markash")
            {
                MessageBox.Show("\t " + Chname + " is dead! \n\n You have to input the number - 12 -");
            }
            else
            {
                MessageBox.Show("\t " + Chname + " is dead! \n\n You have to input the number - 13 -");
            }
                
        }

        public int[,] transitions = //Tabla de transiciones
        {
        //S/I  0   1   2   3   4   5   6   7   8   9   10  11  12  13 
             { 0,  0,  0,  1,  1,  1,  5,  9,  0,  0,  0,  8,  0,  0},// 0 Estado inicial 
             { 1,  1,  1,  2,  3,  4,  5,  0,  1,  1,  1,  1,  1,  1},// 1
             { 1,  7,  1,  2,  2,  2,  6,  2,  2,  2,  2,  2,  2,  2},// 2 
             { 1,  7,  1,  3,  3,  3,  6,  3,  3,  3,  3,  3,  3,  3},// 3 
             { 1,  7,  1,  4,  4,  4,  6,  4,  4,  4,  4,  4,  4,  4},// 4 
             { 0,  6,  0,  5,  5,  5,  5,  5,  5,  5,  5,  5,  5,  5},// 5 
             { 6,  6,  0,  7,  7,  7,  6,  0,  0,  0,  0,  6,  6,  6},// 6 
             { 0,  0,  0,  7,  7,  7,  0,  0,  0,  0,  0,  0,  15, 0},// 7 
             { 8,  8,  8,  7,  7,  7,  6,  8,  8,  8,  8,  8,  8,  8},// 8 
             { 9,  9,  13, 7,  7,  7,  6,  9,  11, 10, 12, 9,  9,  9},// 9 
             { 14, 9,  9,  14, 14, 14, 14, 14, 10, 10, 10, 10, 10, 10},// 10 
             { 14, 9,  9,  14, 14, 14, 14, 14, 11, 11, 11, 11, 11, 11},// 11
             { 14, 9,  9,  14, 14, 14, 14, 14, 12, 12, 12, 12, 12, 12},// 12
             { 14, 9,  9,  14, 14, 14, 14, 14, 14, 14, 14, 13, 13, 13},// 13
             { 14, 0,  0,  7,  7,  7,  6,  14, 14, 14, 14, 8,  14, 16},// 14
             { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0},// 15 Estado final 
             { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0},// 16 Estado final 
        };

    }

    public class Markash : Character
    {
        public int _intActualstate;
        
        public int ActualState
        {
            get { return _intActualstate; }
            set { _intActualstate = value; }
        }

        public Markash()
        {
            _intActualstate = 0;
            Chname = "Markash";

        }

        public void setState(int nextState)
        {
            ActualState = nextState;
        }

        public void readInput(int input) //Read de input and send it to setState
        {
            setState(transitions[_intActualstate, input]); 
        }

        

        public Dictionary<int, string> states_description = new Dictionary<int, string> {
            {0, "Wainting"},{1, "Get ready to defend"},{2, "Defend Left"}, {3, "Defend Right"}, {4, "Defen Up"},
            {5, "Cover ears"},{6, "Stunned"},{7, "Get damage"},{8, "Healing"},{9, "Get ready to attack"},
            {10, "Attack No right"},{11, "Attack no left"},{12, "Attack no up"},{13, "Area long attack"},{14, "Hurting the player"},
            {15, "Suffer"},{16,"Victory Dance"}
        };



        public Dictionary<int, String> statesImageDescription = new Dictionary<int, String>
        {

            {0, Path.Combine(Application.StartupPath, "images", "0.jpg")},
            {1, Path.Combine(Application.StartupPath, "images", "1.jpg")},
            {2, Path.Combine(Application.StartupPath, "images", "2.jpg")},
            {3, Path.Combine(Application.StartupPath, "images", "3.jpg")},
            {4, Path.Combine(Application.StartupPath, "images", "4.jpg")},
            {5, Path.Combine(Application.StartupPath, "images", "5.jpg")},
            {6, Path.Combine(Application.StartupPath, "images", "6.jpg")},
            {7, Path.Combine(Application.StartupPath, "images", "7.jpg")},
            {8, Path.Combine(Application.StartupPath, "images", "8.jpg")},
            {9, Path.Combine(Application.StartupPath, "images", "9.jpg")},
            {10, Path.Combine(Application.StartupPath, "images", "10.jpg")},
            {11, Path.Combine(Application.StartupPath, "images", "11.jpg")},
            {12, Path.Combine(Application.StartupPath, "images", "12.jpg")},
            {13, Path.Combine(Application.StartupPath, "images", "13.jpg")},
            {14, Path.Combine(Application.StartupPath, "images", "14.jpg")},
            {15, Path.Combine(Application.StartupPath, "images", "15.jpg")},
            {16, Path.Combine(Application.StartupPath, "images", "16.jpg")}
        };


        public string getMeaning(string state)
        {
            int statetemp = int.Parse(state);
            return states_description[statetemp].ToString();
        }

        public string getImage(string state)
        {
            int statetemp = int.Parse(state);
            return statesImageDescription[statetemp].ToString();
        }
        
        public void heal(int hp)
        {
            Health += hp; 
        }         

    }

    public class Player : Character
    {

    }
}
