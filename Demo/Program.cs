namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part 01 Generics - Constraint 
            // to add restrictions

            //// comma, mean and
            ////arrangement for constraints is important
            ////primary, secondary,consttructor constraint


            ///////constraint types

            //1.primary constraint [0, 1]
            ////=General primary constraint=> like class
            //where T:class
            //where T:struct
            //where T:enum
            ////=specific primary constraint=> like employee
            //where T:Employee  //mean=>Employee or which inherit from employee


            //2.Secondary constraint [Interface constraint]
            //where T:class, IComparable

            //3.Constructor constraint 
            //where T : new() //have public parameterless constructor





            #endregion


            #region Part 07 Generic Collections - Queue

            //FIFO
            //usecases:
            //banks,ATMS
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(1); //to add on queue
            queue.Enqueue(2);
            queue.Enqueue(3);

            foreach (int i in queue)
            {
               // Console.WriteLine(i);
            }

            #endregion
        }
    }
}
