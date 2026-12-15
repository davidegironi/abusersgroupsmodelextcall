using AB.UsersGroups.Model;
#if NETFRAMEWORK
using AB.UsersGroups.Model.Entity;
#else
using AB.UsersGroups.Model.Entity.Models;
#endif
using AB.UsersPass.Model;
#if NETFRAMEWORK
using AB.UsersPass.Model.Entity;
#else
using AB.UsersPass.Model.Entity.Models;
#endif
using AB.UsersPass.Model.Helpers;
using NUnit.Framework;
using System;
using System.IO;

namespace AB.Data.Model.ExtCall.Test
{
    [TestFixture]
    public class ABUsersGroupsModelExtCall_UsersPassModelTest
    {
        ABUsersPassModel userspassmodel = null;
        ABUsersGroupsModel usersgroupsmodel = null;

        public ABUsersGroupsModelExtCall_UsersPassModelTest()
        {
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

            userspassmodel = new ABUsersPassModel(true);
            usersgroupsmodel = new ABUsersGroupsModel(true);
        }

        [Test]
        public void PassUsers_CanRemove1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUsersPassPassword.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            ugp_users user = usersgroupsmodel.Users.FirstOrDefault(r => r.users_id == passusers.users_id);

            Assert.That(usersgroupsmodel.Users.CanRemove(user), Is.EqualTo(false));

            userspassmodel.PassUsers.Remove(passusers);

            Assert.That(usersgroupsmodel.Users.CanRemove(user), Is.EqualTo(true));

            usersgroupsmodel.Users.Remove(user);
        }

        private string GetRandomString(int length)
        {
            string ret = "";

            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            char[] stringT = new char[length];
            Random random = new Random((int)System.DateTime.Now.Ticks);
            for (int i = 0; i < stringT.Length; i++)
            {
                stringT[i] = chars[random.Next(chars.Length)];
            }
            ret = new String(stringT);

            return ret;
        }
    }
}
