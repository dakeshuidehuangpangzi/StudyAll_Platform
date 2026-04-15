using DAL;
using Models;
using Platform.Extensions.Enum;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlatformViewModel
{
    public partial class DatabaseViewModel:ViewModelBaseValidator
    {
        private readonly ILanguageService languageService;

        public DatabaseViewModel(ILanguageService language)
        {
            TitleContent = "数据表控制";
            ViewModelItems.Add(GloadServices.GloadViewModelServices.GetRequiredService<LoginDataTableViewModel>());
            ViewModelItems.Add(GloadServices.GloadViewModelServices.GetRequiredService<ErrorDataStateViewModel>());
            ViewModelItem = ViewModelItems.FirstOrDefault();
        }

        [ObservableProperty]
        List<IviewModel> viewModelItems = new();
        [ObservableProperty]
        IviewModel? viewModelItem;

    }
}
