using FTAnalyzer.Exports;
using System.Net;

namespace UnitTests
{
    /// <summary>
    /// LostCousinsClient used to judge a login by the lostcousins_user_login cookie, but the site
    /// only sets that cookie for members whose "Auto Log-in on each visit?" preference is Yes - so
    /// every member who chose No was logged in on the site yet reported as a failed login. Success
    /// is now judged by where the login's redirects end up instead.
    /// </summary>
    [TestClass]
    public class LostCousinsLoginTest
    {
        static HttpResponseMessage ResponseEndingAt(string url, HttpStatusCode status = HttpStatusCode.OK) =>
            new(status) { RequestMessage = new HttpRequestMessage(HttpMethod.Get, url) };

        [TestMethod]
        public void SuccessfulLoginLandsOnMembersHome()
        {
            using HttpResponseMessage response = ResponseEndingAt("https://www.lostcousins.com/pages/members/home.mhtml");
            Assert.IsTrue(LostCousinsClient.IsMembersAreaResponse(response));
        }

        // Wrong email/password: the site re-renders the login page with no redirect.
        [TestMethod]
        public void WrongPasswordStaysOnLoginPage()
        {
            using HttpResponseMessage response = ResponseEndingAt("https://www.lostcousins.com/pages/login/");
            Assert.IsFalse(LostCousinsClient.IsMembersAreaResponse(response));
        }

        [TestMethod]
        public void NonOkResponseIsNotLoggedIn()
        {
            using HttpResponseMessage response = ResponseEndingAt("https://www.lostcousins.com/pages/members/home.mhtml", HttpStatusCode.InternalServerError);
            Assert.IsFalse(LostCousinsClient.IsMembersAreaResponse(response));
        }

        [TestMethod]
        public void MissingResponseIsNotLoggedIn()
        {
            Assert.IsFalse(LostCousinsClient.IsMembersAreaResponse(null));
            using HttpResponseMessage noRequest = new(HttpStatusCode.OK);
            Assert.IsFalse(LostCousinsClient.IsMembersAreaResponse(noRequest));
        }
    }
}
