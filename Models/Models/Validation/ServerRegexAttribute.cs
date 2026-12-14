using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Models.Models.Validation
{
    // SC-INP-E03: Server-side Unicode input validation.
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ServerRegexAttribute : ValidationAttribute
    {
        private readonly string _pattern;

        public ServerRegexAttribute(string pattern)
        {
            _pattern = pattern;
        }

        public override bool IsValid(object? value)
        {
            if (value == null)
                return true;

            if (value is not string text)
                return false;

            return Regex.IsMatch(
                text,
                _pattern,
                RegexOptions.None,
                TimeSpan.FromMilliseconds(250));
        }
    }
}