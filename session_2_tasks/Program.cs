namespace session_2_tasks
{

    class person
    {
        public string name;
        public int age;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region task_1
            //Console.WriteLine("Enter a Number: ");
            //int number = int.Parse(Console.ReadLine());
            //Console.WriteLine(number);
            #endregion

            #region task_2
            //string name = "Abdullah";
            //int number = int.Parse(name);
            // the exception error will hapen we should use int.tryparse to avoid this error
            #endregion

            #region task_3
            //float x = 3.15f;
            //float y = 0.5f;
            //float sum = x + y;
            //Console.WriteLine(sum);

            #endregion

            #region task_4
            //string Name = "Abdullah Mhrous";
            //string result = Name.Substring(9, 6);
            //Console.WriteLine(result);
            #endregion

            #region task_5
            //int a = 10;
            //int b = a;
            //a = 20;
            //Console.WriteLine(a);  //20
            //Console.WriteLine(b);  //10
           // لأن int هو Value Type، لذلك b أخذ نسخة من قيمة a وليس نفس المتغير.
            #endregion

            #region task_6

            //person person1 = new person();

            //    person1.name = "abdullah";
            //    person1.age = 18;

            //    person person2 = person1;

            //    person2.name = "ali";
            //    person2.age = 20;

            //    Console.WriteLine("Person1:");
            //    Console.WriteLine(person1.name);
            //    Console.WriteLine(person1.age);

            //    Console.WriteLine("\nPerson2:");
            //    Console.WriteLine(person2.name);
            //    Console.WriteLine(person2.age);

            //person1,person2 يشيران الي نفس الobject in heap
            #endregion

            #region task_7
            // string fname = "abdullah";
            //string lname = "mhrous";
            //string fullname = fname +" "+ lname;
            //Console.WriteLine(fullname);
            #endregion

            #region task_8
            int d;
            d = Convert.ToInt32(!(30 < 20));
            //output => A value 1 will be assigned to d.
            #endregion

            #region task_9
            Console.WriteLine(13 / 2 + " " + 13 % 2);
            //output =>  6 1
            #endregion

            #region task_10
            int num = 1, z = 5;

            if (!(num <= 0))
                Console.WriteLine(++num + z++ + " " + ++z);
            else
                Console.WriteLine(--num + z-- + " " + --z);

            //output => 7 7
            #endregion
        }
    }
}
