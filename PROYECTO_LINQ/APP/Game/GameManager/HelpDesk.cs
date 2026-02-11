namespace HelpDesk
{
    public static class HelpDeskMethods
    {
        public static void WaitForKeyPress()
        {
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey(true);
        }
    }    
}