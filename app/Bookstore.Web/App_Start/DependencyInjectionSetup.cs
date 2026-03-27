using Amazon.Rekognition;
using Amazon.S3;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using BobsBookstoreClassic.Data;
using Bookstore.Data;
using Bookstore.Data.FileServices;
using Bookstore.Data.ImageResizeService;
using Bookstore.Data.ImageValidationServices;
using Bookstore.Data.Repositories;
using Bookstore.Domain;
using Bookstore.Domain.Addresses;
using Bookstore.Domain.Books;
using Bookstore.Domain.Carts;
using Bookstore.Domain.Customers;
using Bookstore.Domain.Offers;
using Bookstore.Domain.Orders;
using Bookstore.Domain.ReferenceData;
using Bookstore.Web.Helpers;
using Microsoft.AspNetCore.Builder;

namespace Bookstore.Web
{
    public static class DependencyInjectionSetup
    {
        public static void ConfigureContainer(WebApplicationBuilder builder, string webRootPath)
        {
            builder.Host.ConfigureContainer<ContainerBuilder>((context, containerBuilder) =>
            {
                containerBuilder.RegisterType<BookService>().As<IBookService>();
                containerBuilder.RegisterType<OrderService>().As<IOrderService>();
                containerBuilder.RegisterType<ReferenceDataService>().As<IReferenceDataService>();
                containerBuilder.RegisterType<OfferService>().As<IOfferService>();
                containerBuilder.RegisterType<CustomerService>().As<ICustomerService>();
                containerBuilder.RegisterType<AddressService>().As<IAddressService>();
                containerBuilder.RegisterType<ShoppingCartService>().As<IShoppingCartService>();
                containerBuilder.RegisterType<ImageResizeService>().As<IImageResizeService>();

                var connectionString = BookstoreConfiguration.GetConnectionString("BookstoreDatabaseConnection");
                containerBuilder.RegisterType<ApplicationDbContext>()
                    .WithParameter("connectionString", connectionString)
                    .InstancePerLifetimeScope();

                containerBuilder.RegisterType<CustomerRepository>().As<ICustomerRepository>();
                containerBuilder.RegisterType<AddressRepository>().As<IAddressRepository>();
                containerBuilder.RegisterType<BookRepository>().As<IBookRepository>();
                containerBuilder.RegisterType<OfferRepository>().As<IOfferRepository>();
                containerBuilder.RegisterType<ShoppingCartRepository>().As<IShoppingCartRepository>();
                containerBuilder.RegisterType<OrderRepository>().As<IOrderRepository>();
                containerBuilder.RegisterType<ReferenceDataRepository>().As<IReferenceDataRepository>();

                containerBuilder.RegisterGeneric(typeof(PaginatedList<>))
                    .As(typeof(IPaginatedList<>))
                    .InstancePerLifetimeScope();

                if (BookstoreConfiguration.GetSetting("Services/FileService") == "aws")
                {
                    containerBuilder.RegisterType<AmazonS3Client>().As(typeof(IAmazonS3));
                    containerBuilder.RegisterType<S3FileService>().As<IFileService>();
                }
                else
                {
                    containerBuilder.RegisterInstance(new LocalFileService(webRootPath)).As<IFileService>();
                }

                if (BookstoreConfiguration.GetSetting("Services/ImageValidationService") == "aws")
                {
                    containerBuilder.Register(c => new AmazonRekognitionClient()).As(typeof(IAmazonRekognition));
                    containerBuilder.RegisterType<RekognitionImageValidationService>().As<IImageValidationService>();
                }
                else
                {
                    containerBuilder.RegisterType<LocalImageValidationService>().As<IImageValidationService>();
                }

                if (BookstoreConfiguration.GetSetting("Services/Authentication") != "aws")
                {
                    containerBuilder.RegisterType<LocalAuthenticationMiddleware>();
                }
            });
        }
    }
}