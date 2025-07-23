using BloodDonationSupportSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Helper
{
    public class CommonMethod
    {
        private readonly BloodDonationSystemContext _context;
        public CommonMethod(BloodDonationSystemContext context)
        {
            _context = context;
        }

        public int GenerateID()
        {
            var lastID = _context.Users.OrderByDescending(d => d.UserId).Select(d => d.UserId)
                .FirstOrDefault();
            if (lastID == 0)
            {
                return 1;
            }
            return lastID + 1;
        }
        public string ComposeFullAddress(string Address, string District)
        {
            return $"{Address}, {District}, TP Hồ Chí Minh";
        }
    }
}
