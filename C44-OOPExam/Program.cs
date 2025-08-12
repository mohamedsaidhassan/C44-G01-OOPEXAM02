using C44_OOPExam;

namespace ExamApp;
internal class App
{
    private  static void Main()
    {
        Console.Write("Enter Subject ID");
        int id = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Subject Name");
        string? subj_name = Console.ReadLine() ?? "that default subjname";

        Console.WriteLine("Enter 1 for Practical Exam 2 for Final Exam");
        int Exam_Type = Convert.ToInt32(Console.ReadLine());

        Subject Exam_Subject = new Subject(id, subj_name, Exam_Type);

        Exam_Subject.Create_Exam();

        Exam_Subject.subj_Show_Exam();

        Exam_Subject.Final_Result();



    }


}
