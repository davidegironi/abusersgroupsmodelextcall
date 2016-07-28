#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Linq;
using AB.Settings.Model;

namespace AB.Data.Model.ExtCall
{
    class GenericDataRepositoryExtCall : IGenericDataRepositoryExtCall
    {
        ABSettingsModel settingsmodel = null;

        public object CallerRepository { get; set; }

        public GenericDataRepositoryExtCall(object callerRepository)
        {
            this.CallerRepository = callerRepository;
            settingsmodel = new ABSettingsModel(false);
        }

        public string DataModelNameAttached
        {
            get { return "ABUsersGroupsModel"; }
        }

        public GenericDataModel.ExtCallAttachPoint[] EnabledAttachPoints
        {
            get { return new GenericDataModel.ExtCallAttachPoint[] { GenericDataModel.ExtCallAttachPoint.BeforeRemove }; }
        }

        public void AfterAdd(object[] items)
        {
            throw new NotImplementedException();
        }

        public bool AfterCanAdd(object[] items, ref string[] errors)
        {
            throw new NotImplementedException();
        }

        public bool AfterCanRemove(object[] items, ref string[] errors)
        {
            throw new NotImplementedException();
        }

        public bool AfterCanUpdate(object[] items, ref string[] errors)
        {
            throw new NotImplementedException();
        }

        public void AfterRemove(object[] items)
        {
            throw new NotImplementedException();
        }

        public void AfterUpdate(object[] items)
        {
            throw new NotImplementedException();
        }

        public void BeforeAdd(object[] items)
        {
            throw new NotImplementedException();
        }

        public void BeforeRemove(object[] items)
        {
            if (CallerRepository.GetType().Name == "UsersRepository")
            {
                foreach (object item in items)
                {
                    int users_id = (int)item.GetType().GetProperty("users_id").GetValue(item, null);
                    settingsmodel.SettingsValues.Remove(settingsmodel.SettingsValues.List(r => r.users_id == users_id).ToArray());
                }
            }
        }

        public void BeforeUpdate(object[] items)
        {
            throw new NotImplementedException();
        }

    }
}
