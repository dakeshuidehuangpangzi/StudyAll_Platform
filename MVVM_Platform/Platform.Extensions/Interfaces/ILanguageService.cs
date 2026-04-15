using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Platform.Extensions
{
    public interface ILanguageService
    {
        /// <summary>
        /// 切换指定语言
        /// </summary>
        void SwitchLanguage(Elanguage language);
        /// <summary>
        /// 更新多国语言
        /// </summary>
        void UpdateResourceData();
        /// <summary>
        /// 获取当前语言类型
        /// </summary>
        Elanguage GetCurrentLanguage();
        /// <summary>
        /// 获取指定语言的资源
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        string GetResoureValue(string key);

        string GetResoureValue(Elanguage language ,string key);
    }
}
