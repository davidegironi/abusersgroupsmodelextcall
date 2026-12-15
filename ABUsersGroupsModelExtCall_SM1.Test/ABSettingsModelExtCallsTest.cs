using AB.Settings.Model;
#if NETFRAMEWORK
using AB.Settings.Model.Entity;
#else
using AB.Settings.Model.Entity.Models;
#endif
using AB.UsersGroups.Model;
#if NETFRAMEWORK
using AB.UsersGroups.Model.Entity;
#else
using AB.UsersGroups.Model.Entity.Models;
#endif
using NUnit.Framework;
using System;
using System.IO;

namespace AB.Data.Model.ExtCall.Test
{
    [TestFixture]
    public class ABSettingsModelExtCallsTest
    {
        ABSettingsModel settingsmodel = null;
        ABUsersGroupsModel usersgroupsmodel = null;

        public ABSettingsModelExtCallsTest()
        {
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

            settingsmodel = new ABSettingsModel(true);
            usersgroupsmodel = new ABUsersGroupsModel(true);
        }

        [Test]
        public void SettingsMembers_Remove1()
        {
            string users_username = GetRandomString(8);
            string users_displayname = GetRandomString(8);

            ugp_users users = new ugp_users();
            users.users_username = users_username;
            users.users_displayname = users_displayname;
            usersgroupsmodel.Users.Add(users);

            string applications_name = GetRandomString(8);
            set_applications applications = new set_applications();
            applications.applications_name = applications_name;
            settingsmodel.Applications.Add(applications);

            string modules_name = GetRandomString(8);
            set_modules modules = new set_modules();
            modules.applications_id = applications.applications_id;
            modules.modules_name = modules_name;
            settingsmodel.Modules.Add(modules);

            string settings_name = GetRandomString(8);
            set_settings settings = new set_settings();
            settings.modules_id = modules.modules_id;
            settings.settings_name = settings_name;
            settingsmodel.Settings.Add(settings);

            set_settingsvalues settingsvalues = new set_settingsvalues();
            settingsvalues.settings_id = settings.settings_id;
            settingsvalues.users_id = users.users_id;
            settingsvalues.settingsvalues_value = "1";

            settingsmodel.SettingsValues.Add(settingsvalues);
            int settingsvalues_id = settingsvalues.settingsvalues_id;

            Assert.That(settingsmodel.SettingsValues.Find(settingsvalues_id), Is.Not.EqualTo(null));

            usersgroupsmodel.Users.Remove(users);

            Assert.That(settingsmodel.SettingsValues.Find(settingsvalues_id), Is.EqualTo(null));

            settingsmodel.Settings.Remove(settings);
            settingsmodel.Modules.Remove(modules);
            settingsmodel.Applications.Remove(applications);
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
