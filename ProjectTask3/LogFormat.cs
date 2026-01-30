using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTask3
{
    public class LogFormat
    {
        /// <summary>
        /// Дата логгирования
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// Время логгирования
        /// </summary>
        public string Time { get; set; }

        /// <summary>
        /// Уровень логгирования
        /// </summary>
        public string Level { get; set; }

        /// <summary>
        /// Метод логгирования
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// Сообщение логгирования
        /// </summary>
        public string Message { get; set; }
    }
}
