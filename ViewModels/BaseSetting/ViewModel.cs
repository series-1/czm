using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ViewModels.Base;
using ViewModels.Log;

namespace ViewModels.BaseSetting
{
    public class ViewModel : NotifyBase
    {
        public ViewModel()
        {
        }

        public ThemeSet themeSet { get; set; } = new ThemeSet();
        /// <summary>
        /// 日志写入
        /// </summary>
        private LogAdd LogAdd = new LogAdd();
        public void openLog()
        {
            LogAdd.openLogText();
        }
        /// <summary>
        /// 打开日志
        /// </summary>
        public RelayCommandBase OpenLog
        {
            get
            {
                return new RelayCommandBase((arg) =>
                {
                    openLog();
                });
            }
        }
        /// <summary>
        /// 打开日志文件夹
        /// </summary>
        public RelayCommandBase OpenLogFolder
        {
            get
            {
                return new RelayCommandBase((arg) =>
                {
                    LogAdd.openLogFolder();
                });
            }
        }
        public void deleteLog()
        {
            LogAdd.deleteLogfile();
        }
        /// <summary>
        /// 删除日志
        /// </summary>
        public RelayCommandBase DeleteLog
        {
            get
            {
                return new RelayCommandBase((arg) =>
                {
                    deleteLog();
                });
            }
        }





    }

    /// <summary>
    /// 命令绑定实现
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object> m_execute;
        private readonly Predicate<object> m_canExecute;

        public RelayCommand(Action<object> execute)
        {
            this.m_execute = execute;
        }

        public RelayCommand(Action<object> execute, Predicate<object> canExecute)
        {
            this.m_execute = execute;
            this.m_canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            if (m_canExecute == null)
                return true;

            return m_canExecute(parameter);
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public void Execute(object parameter)
        {
            this.m_execute(parameter);
        }
    }
}
