using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_OOPExam
{
    public abstract class Exam
    {
        public double Exam_Time { get; set; }
        public  int question_number { get; set; }

        

        public Exam(double Exam_Time , int question_number) 
        {
            this.Exam_Time = Exam_Time;
            this.question_number = question_number;
        }
        public abstract void Show_Exam();

        public abstract void Show_Result();


    }





    public class Final_Exam: Exam
    {
        public List<Base_Question> questions { get; set; } = new List<Base_Question>();
        public Final_Exam(double Exam_Time,int question_number) :base(Exam_Time,question_number)
        {

        }

        public void FinalEXAM_ADD_Q(Base_Question quest, int quest_type)
        {
            // 1 for boolean , 2 for MCQ
            
            if (questions.Count <= question_number)
            {
               

                if (quest_type == 1)
                {
                    questions.Add(new Bool_Question(quest.Bq_Header, quest.Bq_Body, quest.Bq_Mark,
                        quest.answerList, quest.correct_answer));
                }
                else if (quest_type == 2)
                {
                    questions.Add(new MCQ_Question(quest.Bq_Header, quest.Bq_Body, quest.Bq_Mark,
                        quest.answerList, quest.correct_answer));
                }
            }

            else
            {
                Console.WriteLine("you reach the max number of Questions");
            }
        }
        public override void Show_Exam()
        {
            foreach (Base_Question quest in questions)
            {
                quest.Display();// while adding the question I casted it to it's type
                // so every type T/F or MCQ should use it's own Display methode
            }
        }

        public override void Show_Result()
        {
            foreach (Base_Question quest in questions)
            {
                quest.Final_Display();
            }
        }

    }



    public class Practical_Exam: Exam 
    {
        public List<MCQ_Question> questions { get; set; } = new List<MCQ_Question>();
        public Practical_Exam(double Exam_Time, int question_number) : base(Exam_Time, question_number)
        {

        }

        public void PracticalExam_ADD_Q(MCQ_Question quest)
        {
          
            if (questions.Count <= question_number)
            {
 
             
               questions.Add(new MCQ_Question(quest.Bq_Header, quest.Bq_Body, quest.Bq_Mark,
                  quest.answerList, quest.correct_answer));
             
            }
            else
            {
                Console.WriteLine("you reach the max number of Questions");
            }
        }
        public override void Show_Exam()
        {
            foreach (MCQ_Question quest in questions)
            {
                quest.Display();// while adding the question I casted it to it's type
                // so every type T/F or MCQ should use it's own Display methode
            }
        }

        public override void Show_Result()
        {
            foreach (MCQ_Question quest in questions)
            {
                quest.Final_Display();
            }
        }



    }
}
