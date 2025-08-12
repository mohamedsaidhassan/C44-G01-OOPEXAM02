using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_OOPExam
{
    // just container for the question data and set it using constructor with 
    // abstract display method will be overrided to show the quetstion and answers
    public abstract class Base_Question
    {
        public string Bq_Header {  get; set; }
        public string Bq_Body { get; set; }
        
        public int Bq_Mark { get; set; }

        public Answers[] answerList { get; set; }
        public int correct_answer {  get; set; }
       public static int grade;

      public Base_Question(string Bq_Header, string Bq_Body ,
          int Bq_Mark, Answers[] answerList,int correct_answer) 
        {
            this.Bq_Header = Bq_Header;
            this.Bq_Body = Bq_Body;
            this.answerList = answerList;
            this.Bq_Mark = Bq_Mark;
            this.correct_answer = correct_answer;

        }

        public abstract void Display();

        public abstract void Final_Display();





    }
    //   class for True and False it takes the question data and display it 
    public class Bool_Question : Base_Question
    {
       
        int choose_answer;
       
        public Bool_Question(string Bq_Header, string Bq_Body,
          int Bq_Mark, Answers[] answerList, int correct_answer) :
            base(Bq_Header, Bq_Body, Bq_Mark,answerList,correct_answer)
        {
        
        }


        public override void Display() 
        {
            Console.WriteLine($"Q:{Bq_Header}  {Bq_Body}");
            Console.WriteLine($"{Bq_Mark} points");
            Console.WriteLine("choose True or False");
            foreach (Answers answer in this.answerList)
            { 
                Console.WriteLine($"{answer.AnswerId}- {answer.AnswerText}"); 
            }
            Console.WriteLine("what is your Answer");
           choose_answer = Convert.ToInt32( Console.ReadLine( ));

            if (choose_answer == this.correct_answer)
            {
                Base_Question.grade = Base_Question.grade + Bq_Mark;


            }
            
        }

        public override void Final_Display() 
        {
            Console.WriteLine($"Q:{Bq_Header}  {Bq_Body}");
            Console.WriteLine($"{Bq_Mark} points");
            Console.WriteLine("choose True or False");
            foreach (Answers answer in this.answerList)
            {
                Console.WriteLine($"{answer.AnswerId}- {answer.AnswerText}");
            }
            Console.WriteLine($"The Right answer is {correct_answer}");
            Console.WriteLine($" you got{grade}");

        }
       
    }

    //   class for MCQ it takes the question data and display it 
    public class MCQ_Question: Base_Question
    {

      
        int choose_answer;
        public MCQ_Question(string Bq_Header, string Bq_Body,
      int Bq_Mark, Answers[] answerList, int correct_answer) :
        base(Bq_Header, Bq_Body, Bq_Mark, answerList, correct_answer)
        {
        }


        public override void Display()
        {
            Console.WriteLine($"Q:{Bq_Header}  {Bq_Body}");
            Console.WriteLine($"{Bq_Mark} points");
            Console.WriteLine("choose the correct answer");
            // 
            foreach (Answers answer in this.answerList)
            {
                Console.WriteLine($"{answer.AnswerId}- {answer.AnswerText}");
            }
            Console.WriteLine("what is your Answer");
            choose_answer = Convert.ToInt32(Console.ReadLine());

            if (choose_answer == this.correct_answer)
            {
                Base_Question.grade = Base_Question.grade + Bq_Mark;
            }
        }


        public override void Final_Display()
        {
            Console.WriteLine($"Q:{Bq_Header}  {Bq_Body}");
            Console.WriteLine($"{Bq_Mark} points");
            Console.WriteLine("choose True or False");
            foreach (Answers answer in this.answerList)
            {
                Console.WriteLine($"{answer.AnswerId}- {answer.AnswerText}");
            }
            Console.WriteLine($"The Right answer is {correct_answer}");
            Console.WriteLine($" you got{grade}");

        }




    }


}
