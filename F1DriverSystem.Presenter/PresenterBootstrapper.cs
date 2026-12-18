using System;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;
using Ninject;

namespace F1DriverSystem.Presenter
{
    /// <summary>
    /// Composition Root для MVP-приложения: собирает зависимости через Ninject и связывает View с Presenter.
    /// </summary>
    public sealed class PresenterBootstrapper : IDisposable
    {
        private readonly IKernel kernel;
        private readonly MainPresenter presenter;
        private bool disposed;

        private PresenterBootstrapper(IKernel kernel, MainPresenter presenter)
        {
            this.kernel = kernel;
            this.presenter = presenter;
        }

        public static PresenterBootstrapper Start(IMainView mainView)
        {
            if (mainView == null) throw new ArgumentNullException(nameof(mainView));
            IKernel kernel = new StandardKernel(new SimpleConfigModule(), new PresenterModule(mainView));
            try
            {
                MainPresenter presenter = kernel.Get<MainPresenter>();
                return new PresenterBootstrapper(kernel, presenter);
            }
            catch
            {
                kernel.Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            presenter.Dispose();
            kernel.Dispose();
        }
    }
}
