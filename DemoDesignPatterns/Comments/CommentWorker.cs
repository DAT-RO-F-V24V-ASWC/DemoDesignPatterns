using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoDesignPatterns.Comments
{
    /// <summary>
    /// Silly class with silly method
    /// </summary>
    public class CommentWorker
    {

        /// <summary>
        /// Silly method that multiply x with n
        /// </summary>
        /// <param name="x">Integer to be muliplied</param>
        /// <param name="n">String that define the mulitiplier only 2 or 3 defined</param>
        /// <returns>the multiplum of x and n</returns>
        /// <exception cref="ArgumentNullException">n must have a value but was null or empty</exception>
        /// <exception cref="ArgumentException">Only '2' or '3' is supported</exception>
        /// <exception cref="NotImplementedException">dummy</exception>
        public int SomeSillyMethod(int x, String n)
        {
            if (string.IsNullOrWhiteSpace(n)) throw new ArgumentNullException("n must have a value but was null or empty");
            if (!(n == "2" || n == "3")) throw new ArgumentException("Only '2' or '3' is supported but was " + n);
            switch (n)
            {
                case "2": return x * 2;
                case "3": return x * 3;
            }
            throw new NotImplementedException("");
        }
    }
}
