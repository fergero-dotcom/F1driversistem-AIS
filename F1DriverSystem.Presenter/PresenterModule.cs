using System;
using F1DriverSystem.Shared;
using Ninject.Modules;

namespace F1DriverSystem.Presenter
{
    /// <summary>
    /// Регистрирует представление и презентер в Ninject-контейнере.
    /// </summary>
    public sealed class PresenterModule : NinjectModule
    {
        private readonly IMainView mainView;

        public PresenterModule(IMainView mainView)
        {
            this.mainView = mainView ?? throw new ArgumentNullException(nameof(mainView));
        }

        public override void Load()
        {
            Bind<IMainView>().ToConstant(mainView);
            Bind<MainPresenter>().ToSelf().InSingletonScope();
        }
    }
}
