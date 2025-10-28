namespace Application
{
    public static class QueryUtils
    {
        public static bool DatesOverlap(DateTime existingCheckIn, DateTime existingCheckOut, DateTime desiredCheckIn, DateTime desiredCheckOut)
        {
            return (existingCheckOut <= desiredCheckIn || desiredCheckOut <= existingCheckIn);
        }

        public static (int deluxes, int doubles, int singles) DetermineRoomsRequired(int guests)
        {
            int deluxes = Math.DivRem(guests, 4, out int rem);
            int doubles = rem / 2;
            int singles = rem % 2;
            return (deluxes, doubles, singles);
        }
    }
}
