using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Base;

namespace ViewModels.Set
{
    public class ViewModel: NotifyBase
    {
        public ViewModel()
        {
            themeSet.getTheme();

        }
        public ThemeSet themeSet { get; set; } = new ThemeSet();
    }
}
