using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cybersecurityawarenesschatbot.Services
{
    public class ChatbotService
    {
        public string GetResponse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "Please ask a cybersecurity question.";

            input = input.ToLower();

            if (input.Contains("password"))
                return "Use strong passwords with at least 12 characters, including letters, numbers, and symbols.";

            if (input.Contains("phishing"))
                return "Phishing emails often contain urgent language, suspicious links, and requests for personal information.";

            if (input.Contains("mfa") || input.Contains("multi-factor"))
                return "Multi-factor authentication adds an extra layer of security beyond your password.";

            if (input.Contains("vpn"))
                return "A VPN encrypts your internet traffic and protects your privacy on public networks.";

            if (input.Contains("malware"))
                return "Malware is malicious software that can damage or steal information from your device.";

            if (input.Contains("safe browsing"))
                return "Only visit trusted websites and avoid downloading files from unknown sources.";

            return "I can help with topics like passwords, phishing, malware, VPNs, MFA, and safe browsing.";
        }
    }
}
