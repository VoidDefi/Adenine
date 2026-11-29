using Adenine.CodeObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Adenine.Commands
{
    internal class SetCodeFilesIconsCommand : Command
    {
        public override string Name => "setcodeicons";

        public override string Description => $"install icons to Adenine code file ({Colors.Orange}Not recommended!{Colors.Gray})";

        public override Argument[] Arguments => [];

        public override bool Execute(string[] args)
        {
            IconsSetter.SetDefaultIcons(true);
            Console.WriteLine($"Code Icons installed!");

            return true;
        }

        private int GetLength(Command command)
        {
            int length = command.Name.Length;

            for (int i = 0; i < command.Arguments.Length; i++)
            {
                length += command.Arguments[i].Name.Length + 1;
            }

            return length;
        }

        private void WriteCommand(Command command, int maxLength)
        {
            int length = command.Name.Length;
            string commandHelp = command.Name;

            if (command.Arguments.Length > 0)
            {
                commandHelp += Colors.Yellow;
            }

            for (int i = 0; i < command.Arguments.Length; i++)
            {
                length += command.Arguments[i].Name.Length + 1;
                commandHelp += $" {command.Arguments[i].Name}";
            }

            commandHelp += new string(' ', maxLength - length);

            Console.WriteLine($" {commandHelp} {Colors.Gray}- {command.Description}{Colors.Reset}");
        }
    }
}
