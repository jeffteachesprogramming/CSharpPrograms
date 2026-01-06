/*
 *      Fifth Iteration:
 *      
 *  	This is a body mass index (BMI) program. BMI is a
 *  	measure of body fat and is commonly used within the
 *  	health industry to determine whether your weight is
 *  	healthy.
 *	
 *  	BMI applies to both adult men and women and is the
 *  	calculation of body weight in relation to height. 
 *	
 *		The program will prompt a user for their height
 *		(between constants 12 and 96 inches) and weight
 *		(between constants 1 and 777 pounds).
 *
 *  	BMI is then calculated using the following formula:
 *	
 *  	BMI = 703 * weight / (height * height)
 *	
 *  	A high BMI can indicate high body fatness. The BMI
 *  	categories use the following chart:
 *
 *      BMI						CATEGORY
 *      =========================================
 *  	< 18.5				Person is underweight
 *  	>= 18.5 and < 25.0	Person is optimal weight
 *  	>= 25.0 and < 30.0	Person is overweight
 *  	>= 30.0				Person is obese
 *
 *      In this third iteration, we will use functions
 *      and add error handling.
 *      
 *      We will also use the MINHEIGHT, MAXHEIGHT,
 *      MINWEIGHT, and MAXWEIGHT constants in this
 *      program iteration.
 *      
 *      In the fourth iteration, we will introduce
 *      data validation. We will create 2 generic
 *      data validation functions which we will
 *      eventually put into a class library and be
 *      able to use both in console and GUI apps.
 *      
 *      In this iteration of the BMI console app, we
 *      will use the Validation class library and in
 *      particular, the ValidationBoth.cs file, which
 *      has been successfully implemented/used in the
 *      BMI GUI version 05.
 */

using System;
using static System.Console;
using ValidationLib;

namespace FifthIterationBMIConsole
{
    internal class Program
    {
        //  Program constants
        const int MINHEIGHT = 12;  //  Minimum height allowed
        const int MAXHEIGHT = 96;  //  Maximum height allowed
        const int MINWEIGHT = 1;  //  Minimum weight allowed
        const int MAXWEIGHT = 777;  //  Maximum eight allowed

        const double MINOPT = 18.5; //  Minimum optimal BMI
        const double MINOVER = 25.0; //  Minimum overweight BMI
        const double MINOBESE = 30.0; //  Minimum obese BMI

        const string UNDER = "UNDERWEIGHT";
        const string OPTIMAL = "OPTIMAL WEIGHT";
        const string OVER = "OVERWEIGHT";
        const string OBESE = "OBESE";

        static void Main(string[] args)
        {
            string heightStr = "";  // height string
            string weightStr = "";  // weight string
            int height = 0;         //  height in inches
            int weight = 0;         //  weight in pounds
            double bmi = 0.0;       //  calculated BMI
            string bmiStatus = "";  //  BMI status (under, etc.)

            Write("Welcome To BMI Version 05\n\n");

            while(1 == 1)
            {
                Clear();
                try
                {
                    //  Input height
                    Write("\nPlease enter a height " +
                          "between " + MINHEIGHT + " and " +
                          MAXHEIGHT + ": ");
                    heightStr = ReadLine();

                    //  Input weight
                    Write("\nPlease enter a weight " +
                          "between " + MINWEIGHT + " and " +
                          MAXWEIGHT + ": ");
                    weightStr = ReadLine();

                    //  Check the validity of both
                    //  the height (must be present,
                    //  must be an integer, and
                    //  must be between 12 and 96;
                    //
                    //  and the weight (must be present,
                    //  must be an integer, and
                    //  must be between 1 and 777;

                    if (isTheDataValid(heightStr,
                                       weightStr))
                    {
                        //  If both height and weight
                        //  were validated, parse
                        //  the heightStr to height
                        //  parse the weightStr to weight
                        height = int.Parse(heightStr);
                        weight = int.Parse(weightStr);

                        //  Call function to calculate BMI
                        bmi = CalculateBMI(height, weight);

                        //  Call function to calculate BMI Status
                        bmiStatus = CalculateBMIStatus(bmi);

                        //  Call function to print out height,
                        //  weight, bmi, and bmiStatus
                        WriteOutAllStatistics(height, weight,
                                              bmi, bmiStatus);
                        ReadLine();
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }

                Write("Hit any key to run the program again: ");
                ReadLine();
            }
        }

        static double CalculateBMI(int height,
                                   int weight)
        {
            //  Calculate BMI using the Imperial formula
            //  of bmi = 703 * weight / (height squared)
            return 703.0 * weight / (height * height);
        }

        static string CalculateBMIStatus(double bmi)
        {
            string bmiStatus = "";

            //  Calculate BMI status based on BMI
            if (bmi < MINOPT)
            {   //  BMI < 18.5
                bmiStatus = UNDER;
            }
            else if (bmi < MINOVER)
            {   //  BMI >= 18.5 && < 25.0
                bmiStatus = OPTIMAL;
            }
            else if (bmi < MINOBESE)
            {   //  BMI >= 25.0 && < 30.0
                bmiStatus = OVER;
            }
            else
            {   //  BMI >= 30.0
                bmiStatus = OBESE;
            }

            return bmiStatus;
        }

        static void WriteOutAllStatistics(
                    int height, int weight,
                    double bmi, string bmiStatus)
        {
            //  Write out all statistics
            WriteLine("\n\nHeight:      " + height.ToString());
            WriteLine("Weight:      " + weight.ToString());
            WriteLine("BMI:         " + bmi.ToString("f2"));
            WriteLine("BMI Status: " + bmiStatus);

            Write("Hit any key to continue: ");
            ReadLine();
        }

        //  IsTheDataValid() function
        static bool isTheDataValid(string heightStr,
                                   string weightStr)
        {
            //  Success flag
            //  Returns true if all is OK
            //  Returns false if all not OK
            bool isSuccess = true;

            //  Error message to show any/all
            //  errors that may occur with data
            string errMsg = "";

            //  Validate that a height was inputted
            var (msg, ok) = ValidationBoth.isThereInput
                                    (heightStr, "Height ");

            //  Add msg to errMsg
            errMsg += "\n" + msg;

            //  Measure current value of isSuccess with ok
            isSuccess &= ok;

            //  Validate that an int was inputted
            (msg, ok) = ValidationBoth.isInt32
                                    (heightStr, "Height ");
            //  Add msg to errMsg
            errMsg += "\n" + msg;

            //  Measure current value of isSuccess with ok
            isSuccess &= ok;

            //  Validate that the value is
            //  within range (12 - 96)
            (msg, ok) = ValidationBoth.isWithinRange
                                    (heightStr, "Height ",
                                    MINHEIGHT, MAXHEIGHT);

            //  Add msg to errMsg
            errMsg += "\n" + msg;

            //  Measure current value of isSuccess with ok
            isSuccess &= ok;

            //  Validate tha a weight was inputted
            (msg, ok) = ValidationBoth.isThereInput
                                    (weightStr, "Weight ");

            //  Add msg to errMsg
            errMsg += "\n" + msg;

            //  Measure current value of isSuccess with ok
            isSuccess &= ok;

            //  Validate that an int was inputted
            (msg, ok) = ValidationBoth.isInt32
                                    (weightStr, "Weight ");
            //  Add msg to errMsg
            errMsg += "\n" + msg;

            //  Measure current value of isSuccess with ok
            isSuccess &= ok;

            //  Validate that the value is
            //  within range (1 - 777)
            (msg, ok) = ValidationBoth.isWithinRange
                                    (weightStr, "Weight ",
                                    MINWEIGHT, MAXWEIGHT);

            //  Add msg to errMsg
            errMsg += "\n" + msg;

            //  Measure current value of isSuccess with ok
            isSuccess &= ok;

            //  If there was any type of error
            //  in either height or weight checks,
            //  errMsg will NOT be empty. So
            //  set isSuccess to false.
            if (errMsg != "")
            {
                isSuccess = false;
                WriteLine("\nThe following error(s) was/were found:");
                Write(errMsg);
            }

            return isSuccess;
        }
    }
}