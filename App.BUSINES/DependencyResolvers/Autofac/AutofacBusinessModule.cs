using App.BUSINES.Abstract;
using App.BUSINES.Concrete;
using App.CORE.Utilities.Interceptors;
using App.CORE.Utilities.Security.JWT;
using App.DAL.Abstract;
using App.DAL.Concrete.EntityFramework;
using Autofac;
using Autofac.Extras.DynamicProxy;
using Castle.DynamicProxy;


namespace App.BUSINES.DependencyResolvers.Autofac
{
    public class AutofacBusinessModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {


            builder.RegisterType<UserOperationClaimManager>().As<IUserOperationClaimService>().SingleInstance();
            builder.RegisterType<EfUserOperationClaimDal>().As<IUserOperationClaimDal>().SingleInstance();

            builder.RegisterType<OperationClaimManager>().As<IOperationClaimService>().SingleInstance();
            builder.RegisterType<EfOperationClaimDal>().As<IOperationClaimDal>().SingleInstance();

            builder.RegisterType<VerificationCodeManager>().As<IVerificationCodeService>().SingleInstance();
            builder.RegisterType<EfVerificationCodeDal>().As<IVerificationCodeDal>().SingleInstance();


            builder.RegisterType<UserImageManager>().As<IUserImageService>().SingleInstance();
            builder.RegisterType<EfUserImageDal>().As<IUserImageDal>().SingleInstance();
            builder.RegisterType<UserManager>().As<IUserService>().SingleInstance();
            builder.RegisterType<EfUserDal>().As<IUserDal>().SingleInstance();

            builder.RegisterType<EfInboxDal>().As<IInboxDal>().SingleInstance();
            builder.RegisterType<InboxManager>().As<IInboxService>().SingleInstance();
            builder.RegisterType<EfBookingDal>().As<IBookingDal>().SingleInstance();
            builder.RegisterType<BookingManager>().As<IBookingService>().SingleInstance();

            builder.RegisterType<EfTechniciansDal>().As<ITechniciansDal>().SingleInstance();
            builder.RegisterType<TechniciansManager>().As<ITechniciansService>().SingleInstance();
            builder.RegisterType<EfServicesDal>().As<IServicesDal>().SingleInstance();
            builder.RegisterType<ServiceManager>().As<IServicesService>().SingleInstance();
            builder.RegisterType<EfFeatureDal>().As<IFeatureDal>().SingleInstance();
            builder.RegisterType<FeatureManager>().As<IFeatureService>().SingleInstance();
            builder.RegisterType<EfTestimonialDal>().As<ITestimonialDal>().SingleInstance();
            builder.RegisterType<TestimonialManager>().As<ITestimonialService>().SingleInstance();

            builder.RegisterType<EfAboutSectionDal>().As<IAboutSectionDal>().SingleInstance();
            builder.RegisterType<AboutSectionManager>().As<IAboutSectionService>().SingleInstance();
            builder.RegisterType<EfHeaderBackgroundDal>().As<IHeaderBackgroundDal>().SingleInstance();
            builder.RegisterType<HeaderBackgroundManager>().As<IHeaderBackgroundService>().SingleInstance();
            builder.RegisterType<AuthManager>().As<IAuthService>();
            builder.RegisterType<JwtHelper>().As<ITokenHelper>();

            var assembly = System.Reflection.Assembly.GetExecutingAssembly();

            builder.RegisterAssemblyTypes(assembly).AsImplementedInterfaces()
                .EnableInterfaceInterceptors(new ProxyGenerationOptions()
                {
                    Selector = new AspectInterceptorSelector()
                }).SingleInstance();


        }
    }
}
