// ============================================================
//  KeywordResponder.cs
//
//  Handles all keyword-based response logic for the chatbot.
//  Each cybersecurity topic maps to a list of responses so
//  the bot never gives the exact same answer twice in a row.
// ============================================================

using System;
using System.Collections.Generic;
using System.Linq;

namespace CybersecurityChatbot
{
    internal class KeywordResponder
    {
        // --------------------------------------------------
        // Fields
        // --------------------------------------------------

        private readonly Dictionary<string, List<string>> _responses;
        private readonly Random _random = new Random();

        // Tracks the last response index per keyword so we avoid
        // repeating the same response back-to-back.
        private readonly Dictionary<string, int> _lastIndex = new Dictionary<string, int>();

        // --------------------------------------------------
        // Constructor
        // --------------------------------------------------

        public KeywordResponder()
        {
            _responses = BuildResponseDictionary();
        }

        // --------------------------------------------------
        // Public Methods
        // --------------------------------------------------

        /// <summary>
        /// Scans the user's input for a known keyword.
        /// Returns a randomly selected response for that keyword,
        /// or null if no keyword was matched.
        /// </summary>
        public string? GetResponse(string input)
        {
            string lowered = input.ToLower();

            foreach (KeyValuePair<string, List<string>> entry in _responses)
            {
                if (lowered.Contains(entry.Key))
                {
                    return PickRandom(entry.Key, entry.Value);
                }
            }

            return null;
        }

        /// <summary>
        /// Returns all registered keywords so the bot can list
        /// available topics when the user asks what it can help with.
        /// </summary>
        public List<string> GetAllKeywords()
        {
            return _responses.Keys.ToList();
        }

        // --------------------------------------------------
        // Private Helpers
        // --------------------------------------------------

        /// <summary>
        /// Picks a random entry from the list while avoiding the
        /// same index that was returned last time for this keyword.
        /// </summary>
        private string PickRandom(string key, List<string> options)
        {
            if (options.Count == 1)
                return options[0];

            _lastIndex.TryGetValue(key, out int last);

            int index;
            do
            {
                index = _random.Next(options.Count);
            }
            while (index == last && options.Count > 1);

            _lastIndex[key] = index;
            return options[index];
        }

        /// <summary>
        /// Builds the full keyword dictionary.
        /// Each key is a lowercase phrase matched anywhere in the user input.
        /// Each value is a list of at least two distinct responses.
        /// </summary>
        private static Dictionary<string, List<string>> BuildResponseDictionary()
        {
            return new Dictionary<string, List<string>>
            {
                // --------------------------------------------------
                // PASSWORD
                // --------------------------------------------------
                ["password"] = new List<string>
                {
                    "Use at least 12 characters and mix uppercase, lowercase, numbers, and symbols. " +
                    "Never reuse the same password on more than one site. A password manager like " +
                    "Bitwarden makes this effortless.",

                    "A strong password is your first line of defence. Avoid using your name, " +
                    "birthday, or common words. Try a passphrase like 'BlueSky!River42$' instead " +
                    "of a single dictionary word.",

                    "Change your passwords immediately if a site you use reports a data breach. " +
                    "Check haveibeenpwned.com to see if your email has been exposed in any known leaks."
                },

                // --------------------------------------------------
                // PHISHING
                // --------------------------------------------------
                ["phishing"] = new List<string>
                {
                    "Phishing emails disguise themselves as trusted brands to steal your credentials. " +
                    "Always hover over links before clicking to verify the real destination URL. " +
                    "If in doubt, go directly to the organisation's official website.",

                    "Watch for red flags: urgent subject lines, unexpected attachments, requests for " +
                    "personal information, and sender addresses that look slightly off. Legitimate " +
                    "companies never ask for your password by email.",

                    "Be especially cautious of spear-phishing, which targets you personally by using " +
                    "your name or employer. These attacks are far more convincing than generic spam. " +
                    "Verify unexpected requests by calling the sender directly."
                },

                // --------------------------------------------------
                // PRIVACY
                // --------------------------------------------------
                ["privacy"] = new List<string>
                {
                    "Limit what you share on social media. Attackers use publicly available details " +
                    "to craft convincing scams. South Africa's POPIA law gives you the right to know " +
                    "how your data is collected and used.",

                    "Use a private or incognito window for sensitive browsing sessions. Review app " +
                    "permissions regularly and revoke access that is no longer needed. Read privacy " +
                    "policies before signing up for new services.",

                    "Use unique email aliases for different services so you can trace which platform " +
                    "leaked your address. Services like SimpleLogin let you create throwaway addresses " +
                    "that forward to your real inbox."
                },

                // --------------------------------------------------
                // SCAM
                // --------------------------------------------------
                ["scam"] = new List<string>
                {
                    "If an offer sounds too good to be true, it almost certainly is. Common South " +
                    "African scams include advance-fee fraud, fake job offers, and lottery scams. " +
                    "Never transfer money to someone you have not met in person.",

                    "Be cautious of unsolicited phone calls claiming to be from your bank or SARS. " +
                    "Legitimate institutions never ask for your PIN or one-time password over the phone. " +
                    "Hang up and call the official number directly.",

                    "Romance scams have cost South Africans millions. If someone you met online " +
                    "professes love quickly and then asks for money, report them immediately to SABRIC " +
                    "or your nearest police station."
                },

                // --------------------------------------------------
                // MALWARE
                // --------------------------------------------------
                ["malware"] = new List<string>
                {
                    "Malware includes viruses, trojans, spyware, and ransomware. Keep your antivirus " +
                    "software up to date and run a full scan at least once a week. Unusual slowdowns " +
                    "or pop-ups can be early warning signs of infection.",

                    "Avoid downloading software from unofficial sources. Even trusted sites can be " +
                    "compromised. Verify the digital signature of installers before running them, " +
                    "and never disable your antivirus to install a program.",

                    "USB drives are a common malware vector. Never plug in a device you found or " +
                    "received unexpectedly. Enable autorun protection in Windows so drives cannot " +
                    "execute code the moment they are inserted."
                },

                // --------------------------------------------------
                // RANSOMWARE
                // --------------------------------------------------
                ["ransomware"] = new List<string>
                {
                    "Ransomware encrypts your files and demands payment for the decryption key. " +
                    "Your best defence is maintaining regular offline backups. If infected, " +
                    "do not pay the ransom as there is no guarantee you will recover your data.",

                    "Keep all software and operating systems patched. Most ransomware exploits " +
                    "known vulnerabilities that patches already fix. Report ransomware incidents " +
                    "to ZA-CERT, South Africa's national computer emergency response team.",

                    "Isolate an infected machine immediately by disconnecting it from the network. " +
                    "This prevents the ransomware from spreading to other devices. Contact a " +
                    "professional before attempting any removal yourself."
                },

                // --------------------------------------------------
                // SAFE BROWSING
                // --------------------------------------------------
                ["browsing"] = new List<string>
                {
                    "Only visit sites with HTTPS. The padlock icon in your browser's address bar " +
                    "confirms your connection is encrypted. Avoid entering sensitive information " +
                    "on any site that still uses plain HTTP.",

                    "Install an ad-blocker like uBlock Origin to reduce exposure to malicious " +
                    "advertisements. Malvertising injects malware through ad networks even on " +
                    "legitimate websites you trust.",

                    "Be wary of browser extensions that request excessive permissions. Only install " +
                    "extensions from the official Chrome or Firefox stores. Remove any extension " +
                    "you no longer use."
                },

                // --------------------------------------------------
                // TWO-FACTOR AUTHENTICATION
                // --------------------------------------------------
                ["two factor"] = new List<string>
                {
                    "Two-factor authentication adds a second verification step so that a stolen " +
                    "password alone is not enough to access your account. Enable it on your email " +
                    "and banking accounts first, then everywhere else.",

                    "Use an authenticator app such as Google Authenticator or Authy rather than " +
                    "SMS codes. SIM-swapping attacks can intercept text messages, making app-based " +
                    "2FA significantly more secure.",

                    "Hardware security keys like a YubiKey provide the strongest form of two-factor " +
                    "authentication available to consumers. They are phishing-resistant because they " +
                    "verify the domain before releasing the authentication code."
                },

                ["2fa"] = new List<string>
                {
                    "2FA is one of the single most effective security steps you can take today. " +
                    "Even if your password is leaked in a data breach, an attacker cannot log in " +
                    "without also having access to your second factor.",

                    "Set up backup codes when you enable 2FA and store them somewhere safe offline. " +
                    "If you lose access to your authenticator app, these codes are the only way " +
                    "to regain entry to your account."
                },

                // --------------------------------------------------
                // VPN
                // --------------------------------------------------
                ["vpn"] = new List<string>
                {
                    "A VPN encrypts all traffic between your device and the VPN server, making it " +
                    "unreadable to anyone on the same network. This is essential when using public " +
                    "Wi-Fi at cafes, airports, or hotels.",

                    "Choose a reputable no-log VPN provider. Free VPN services often monetise " +
                    "your browsing data, defeating the purpose of using one. ProtonVPN offers a " +
                    "trustworthy free tier based in Switzerland."
                },

                // --------------------------------------------------
                // WI-FI
                // --------------------------------------------------
                ["wifi"] = new List<string>
                {
                    "Attackers can set up rogue hotspots with names like 'Airport Free WiFi' to " +
                    "intercept your traffic. Always connect through a VPN on public networks and " +
                    "prefer mobile data for anything sensitive.",

                    "Forget public networks after use so your device does not reconnect " +
                    "automatically next time. Keep Wi-Fi turned off when you are not actively " +
                    "using it to prevent passive scanning of your device."
                },

                // --------------------------------------------------
                // ENCRYPTION
                // --------------------------------------------------
                ["encryption"] = new List<string>
                {
                    "Encryption scrambles your data so only authorised parties can read it. " +
                    "Enable BitLocker on Windows to encrypt your hard drive. If your laptop is " +
                    "stolen, the thief cannot access your files without the encryption key.",

                    "Use end-to-end encrypted messaging apps like Signal for sensitive conversations. " +
                    "WhatsApp also uses end-to-end encryption for messages, though metadata " +
                    "such as who you contact and when is still collected."
                },

                // --------------------------------------------------
                // FIREWALL
                // --------------------------------------------------
                ["firewall"] = new List<string>
                {
                    "A firewall filters incoming and outgoing network traffic based on rules. " +
                    "Windows Defender Firewall is enabled by default and you should keep it that way. " +
                    "Regularly review which applications are allowed inbound access.",

                    "Home routers include a basic firewall but business environments benefit from " +
                    "a dedicated next-generation firewall. These inspect packet content rather than " +
                    "just port numbers, blocking sophisticated threats."
                },

                // --------------------------------------------------
                // BACKUP
                // --------------------------------------------------
                ["backup"] = new List<string>
                {
                    "Follow the 3-2-1 rule: keep three copies of your data, on two different types " +
                    "of media, with one stored offsite or in the cloud. Test your backups regularly " +
                    "to confirm they can actually be restored.",

                    "Offline backups are your only reliable defence against ransomware. If your " +
                    "backup drive is connected when ransomware runs, it will encrypt that too. " +
                    "Disconnect external drives after each backup session."
                },

                // --------------------------------------------------
                // IDENTITY THEFT
                // --------------------------------------------------
                ["identity theft"] = new List<string>
                {
                    "Never share your ID number, banking details, or one-time passwords online or " +
                    "over the phone. Check your credit report regularly for accounts you did not " +
                    "open. Report suspected identity theft to the SA Fraud Prevention Service.",

                    "Shred physical documents containing personal information before discarding them. " +
                    "Mail theft is a common source of identity theft. Consider a PO box or locked " +
                    "mailbox if you receive sensitive correspondence."
                },

                // --------------------------------------------------
                // SOCIAL ENGINEERING
                // --------------------------------------------------
                ["social engineering"] = new List<string>
                {
                    "Social engineering exploits human psychology rather than technical vulnerabilities. " +
                    "Attackers create urgency or authority to pressure victims into bypassing normal " +
                    "security checks. Always verify identities before acting on unexpected requests.",

                    "Pretexting, baiting, and vishing are all forms of social engineering. Your " +
                    "IT helpdesk will never ask for your password. If you receive such a request, " +
                    "report it to your security team immediately."
                },

                // --------------------------------------------------
                // UPDATES
                // --------------------------------------------------
                ["updates"] = new List<string>
                {
                    "Software updates patch security vulnerabilities that attackers actively exploit. " +
                    "Enable automatic updates on Windows, your browser, and antivirus software. " +
                    "Outdated software is one of the leading causes of successful breaches.",

                    "Do not ignore router firmware updates. Your router is the gateway to every " +
                    "device on your network. An unpatched router vulnerability can expose all your " +
                    "connected devices to external attackers."
                },

                // --------------------------------------------------
                // EMAIL SECURITY
                // --------------------------------------------------
                ["email security"] = new List<string>
                {
                    "Your email account is a master key to most of your online accounts because " +
                    "password resets are sent there. Use a strong unique password and enable 2FA " +
                    "on your email before anything else.",

                    "Do not click 'Unsubscribe' links in spam emails. This confirms to the sender " +
                    "that your address is active and often results in more spam. Mark it as junk " +
                    "and let your email client's filter handle it."
                },

                // --------------------------------------------------
                // SPYWARE
                // --------------------------------------------------
                ["spyware"] = new List<string>
                {
                    "Spyware silently monitors your activity and sends information back to attackers. " +
                    "Signs of infection include unusual data usage, sluggish performance, and " +
                    "unfamiliar processes in Task Manager. Run Malwarebytes for a thorough scan.",

                    "Only install applications from verified sources such as the Microsoft Store " +
                    "or the developer's official website. Review app permissions carefully and " +
                    "deny access to the microphone or camera if an app has no legitimate need for it."
                },
            };
        }
    }
}
