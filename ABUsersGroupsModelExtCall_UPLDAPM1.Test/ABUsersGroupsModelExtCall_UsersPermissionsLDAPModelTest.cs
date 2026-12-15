using AB.UsersGroups.Model;
#if NETFRAMEWORK
using AB.UsersGroups.Model.Entity;
#else
using AB.UsersGroups.Model.Entity.Models;
#endif
using AB.UsersPermissionsLDAP.Model;
#if NETFRAMEWORK
using AB.UsersPermissionsLDAP.Model.Entity;
#else
using AB.UsersPermissionsLDAP.Model.Entity.Models;
#endif
using NUnit.Framework;
using System;
using System.IO;

namespace AB.Data.Model.ExtCall.Test
{
    [TestFixture]
    public class ABUsersGroupsModelExtCall_UsersPermissionsLDAPModelTest
    {
        ABUsersPermissionsLDAPModel userspermissionsldapmodel = null;
        ABUsersGroupsModel usersgroupsmodel = null;

        public ABUsersGroupsModelExtCall_UsersPermissionsLDAPModelTest()
        {
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

            userspermissionsldapmodel = new ABUsersPermissionsLDAPModel(true);
            usersgroupsmodel = new ABUsersGroupsModel(true);
        }

        [Test]
        public void LDAPUsers_CanRemove1()
        {
            string ldapusers_cn = GetRandomString(8);
            string ldapusers_samaccountusername = GetRandomString(8);
            string ldapusers_dn = GetRandomString(8);
            string ldapusers_guid = GetRandomString(47);

            ugp_ldapusers ldapusers = new ugp_ldapusers();
            ldapusers.ldapusers_cn = ldapusers_cn;
            ldapusers.ldapusers_dn = ldapusers_dn;
            ldapusers.ldapusers_guid = ldapusers_guid;
            ldapusers.ldapusers_samaccountname = ldapusers_samaccountusername;

            userspermissionsldapmodel.LDAPUsers.Add(ldapusers);

            ugp_users user = usersgroupsmodel.Users.FirstOrDefault(r => r.users_id == ldapusers.users_id);

            Assert.That(usersgroupsmodel.Users.CanRemove(user), Is.EqualTo(false));

            userspermissionsldapmodel.LDAPUsers.Remove(ldapusers);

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
