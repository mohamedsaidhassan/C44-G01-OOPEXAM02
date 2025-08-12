using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_OOPExam
{
    public class Subject 
    {
        public int Subject_id { get; set; }
        public string Subject_name { get; set; }
        public Exam subj_Exam { get; set; }
        public int Exam_Type { get; set; }

        public Subject(int subj_id, string subj_name ,int Exam_Type) 
        {
            this.Subject_id = subj_id;
            this.Subject_name = subj_name;

            this.Exam_Type = Exam_Type;
            if (Exam_Type == 1)
            {
                this.subj_Exam = new Practical_Exam(1.2, 0);

            }
            else if (Exam_Type == 2) 
            {
                this.subj_Exam = new Final_Exam(1.2, 0);
            }

        }

        public  void subj_Show_Exam()
        {
            this.subj_Exam.Show_Exam();
        }

        public void Final_Result()
        {
            this.subj_Exam.Show_Result();
        }


        public void Create_Exam() 
        {
           
            if (Exam_Type == 2) // Final 
            {
                Console.WriteLine("Enter Time of the Exam");
                double Exam_time = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("enter number of questions");
               

                int Num_question;
                while (!int.TryParse(Console.ReadLine(), out Num_question))
                {
                    Console.WriteLine("Invalid input. Enter a valid integer ID:");
                }

                subj_Exam = new Final_Exam(Exam_time,Num_question);
                for ( int i =0; i < Num_question;i++)
                {
                    // adding question 
                    Console.WriteLine("""
                    Enter Type of Question 1 for T/F
                                           2 for MCQ                    
                    """);

                    int Q_type = Convert.ToInt32(Console.ReadLine());

                    if (Q_type == 1)
                    {

                        Console.WriteLine("Enter the Question Header");
                        String? quest_Header = Console.ReadLine() ?? "something went wrong";
                        Console.WriteLine("Enter the Question Body");
                        string? quest_Body = Console.ReadLine() ?? "something went wrong";
                        Console.WriteLine("Enter how Points this Question is ");
                        int quest_Mark = Convert.ToInt32(Console.ReadLine());
                      
                        Answers[] quest_answerList = new Answers[2];
                        for (int j = 0; j < 2; j++)
                        {
                            if(j == 0)
                            { 
                                
                                quest_answerList[j] = new Answers(1, "True");

                            }
                            else
                            {
                                quest_answerList[j] = new Answers(2, "False");

                            }
                        }
                        Console.WriteLine("enter the correct answer Id 1 for True 2 for False");
                        int quest_correct_answer = Convert.ToInt32(Console.ReadLine());

                        Bool_Question subj_Ex_quest = new Bool_Question(quest_Header, quest_Body, quest_Mark
                            , quest_answerList, quest_correct_answer);

                        ((Final_Exam)subj_Exam).FinalEXAM_ADD_Q(subj_Ex_quest, 1);
                    }
                    else if (Q_type == 2)
                    {
                        Console.WriteLine("Enter the Question Header");
                        String? quest_Header = Console.ReadLine() ?? "something went wrong";
                        Console.WriteLine("Enter the Question BODY");
                        string? quest_Body = Console.ReadLine() ?? "something went wrong";
                        Console.WriteLine("how much this question");
                        int quest_Mark = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("enter number of Answers");
                        int ANS_num = Convert.ToInt32(Console.ReadLine());
                        Answers[] quest_answerList = new Answers[ANS_num];
                        for (int j = 0; j < ANS_num; j++)
                        {
                            Console.WriteLine("Enter answer ID");
                            int id;
                            while (!int.TryParse(Console.ReadLine(), out id))
                            {
                                Console.WriteLine("Invalid input. Enter a valid integer ID:");
                            }

                            Console.WriteLine($"Enter answer text{i+1}");
                            string text = Console.ReadLine() ?? "not answer provided";
                            quest_answerList[j] = new Answers(id, text);
                        }
                        Console.WriteLine("enter the correct answer Id");
                        int quest_correct_answer = Convert.ToInt32(Console.ReadLine());

                        MCQ_Question subj_Ex_quest = new MCQ_Question(quest_Header, quest_Body, quest_Mark
                            , quest_answerList, quest_correct_answer);

                        ((Final_Exam)subj_Exam).FinalEXAM_ADD_Q(subj_Ex_quest,2);
                    }

                }



            }

            else if(Exam_Type == 1) // practical
            {
                Console.WriteLine("Enter Time of the Exam");
                double Exam_time = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("enter number of questions");
                int Num_question;
                while (!int.TryParse(Console.ReadLine(), out Num_question))
                {
                    Console.WriteLine("Invalid input. Enter a valid integer ID:");
                }


                subj_Exam = new Practical_Exam(Exam_time, Num_question);
                for (int i = 0; i < Num_question; i++)
                {

                    Console.WriteLine("Enter the Question Header");
                    String? quest_Header = Console.ReadLine() ?? "something went wrong";
                    Console.WriteLine("Enter the Question body");
                    string? quest_Body = Console.ReadLine() ?? "something went wrong";

                    int quest_Mark = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("enter number of Answers");
                    int ANS_num = Convert.ToInt32(Console.ReadLine());
                    Answers[] quest_answerList = new Answers[ANS_num];
                    for (int j = 0; j < quest_answerList.Length; j++)
                    {
                        Console.WriteLine("Enter answer ID");
                        int id;
                        while (!int.TryParse(Console.ReadLine(), out id))
                        {
                            Console.WriteLine("Invalid input. Enter a valid integer ID:");
                        }

                        Console.WriteLine($"Enter answer text{i + 1}");
                        string text = Console.ReadLine() ?? "not answer provided";
                        quest_answerList[j] = new Answers(id, text);
                    }
                    Console.WriteLine("enter the correct answer Id");
                    int quest_correct_answer = Convert.ToInt32(Console.ReadLine());

                    MCQ_Question subj_Ex_quest = new MCQ_Question(quest_Header, quest_Body, quest_Mark
                        , quest_answerList, quest_correct_answer);

                    ((Practical_Exam)subj_Exam).PracticalExam_ADD_Q(subj_Ex_quest);
                }
            }

        }












    }
}
