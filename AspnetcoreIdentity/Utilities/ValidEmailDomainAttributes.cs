using System.ComponentModel.DataAnnotations;

namespace AspnetcoreIdentity.Utilities
{
    public class ValidEmailDomainAttributes : ValidationAttribute
    {
        private readonly string allowedDomains;
        public ValidEmailDomainAttributes(string allowedDomains)
        {
            this.allowedDomains = allowedDomains;
        }

        

       public override bool IsValid(object value)
        {
            string[] strings = value.ToString().Split('@');

            return strings[1].ToUpper() == allowedDomains.ToUpper();
           


        }
    }
}
