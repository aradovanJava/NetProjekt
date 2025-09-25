using Commons.Xml.Relaxng;
using System.Xml;

namespace IIS_library
{
    public class XmlValidators
    {
        //XmlXsd Validator
        public static bool XmlXsdValidator(string xmlPath, string xsdPath, out string validationErrors)
        {
            validationErrors = string.Empty;
            var settings = new XmlReaderSettings();
            settings.Schemas.Add(null, xsdPath);
            settings.ValidationType = ValidationType.Schema;

            var errors = new List<string>();
            settings.ValidationEventHandler += (sender, args) =>
            {
                errors.Add(args.Message);
            };

            using (var reader = XmlReader.Create(xmlPath, settings))
            {
                try
                {
                    while (reader.Read()) { }
                }
                catch (Exception ex)
                {
                    errors.Add(ex.Message);
                }
            }

            if (errors.Count > 0)
            {
                validationErrors = string.Join("\n", errors);
                return false;
            }
            return true;
        }

        //XmlRng Validator
        public static bool XmlRngValidator(string xmlPath, string rngPath, out string validationErrors)
        {
            validationErrors = "";
            bool isValid= true;

            try
            {
                using (var xmlReader = XmlReader.Create(xmlPath))
                using (var rngReader = XmlReader.Create(rngPath))
                using (RelaxngValidatingReader validator = new RelaxngValidatingReader(xmlReader, rngReader))
                {
                    while (validator.Read()) { }
                }
            }

            catch (XmlException ex)
            {
                isValid = false;
                validationErrors = ex.Message;
            }
            catch (Exception ex)
            {
                isValid = false;
                validationErrors = ex.Message;
            }

            return isValid;
        }

    }
}
