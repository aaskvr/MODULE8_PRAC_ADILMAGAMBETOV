using System;
using System.Collections.Generic;
using System.Linq;


public interface IReport
{
    string Generate();
}

public class SalesReport : IReport
{
    public string Generate()
    {
        return "Sales Report:\nOrder1 - 10000 KZT\nOrder2 - 15000 KZT\nOrder3 - 8000 KZT";
    }
}

public class UserReport : IReport
{
    public string Generate()
    {
        return "User Report:\nUser1 - Active\nUser2 - Inactive\nUser3 - Active";
    }
}

public abstract class ReportDecorator : IReport
{
    protected IReport _report;
    public ReportDecorator(IReport report)
    {
        _report = report;
    }
    public virtual string Generate()
    {
        return _report.Generate();
    }
}

public class DateFilterDecorator : ReportDecorator
{
    private string _from;
    private string _to;
    public DateFilterDecorator(IReport report, string from, string to) : base(report)
    {
        _from = from;
        _to = to;
    }
    public override string Generate()
    {
        return _report.Generate() + $"\n[Filtered by Date: {_from} - {_to}]";
    }
}

public class SortingDecorator : ReportDecorator
{
    private string _criteria;
    public SortingDecorator(IReport report, string criteria) : base(report)
    {
        _criteria = criteria;
    }
    public override string Generate()
    {
        return _report.Generate() + $"\n[Sorted by {_criteria}]";
    }
}

public class CsvExportDecorator : ReportDecorator
{
    public CsvExportDecorator(IReport report) : base(report) { }
    public override string Generate()
    {
        return _report.Generate() + "\n[Exported to CSV]";
    }
}

public class PdfExportDecorator : ReportDecorator
{
    public PdfExportDecorator(IReport report) : base(report) { }
    public override string Generate()
    {
        return _report.Generate() + "\n[Exported to PDF]";
    }
}


public interface IInternalDeliveryService
{
    void DeliverOrder(string orderId);
    string GetDeliveryStatus(string orderId);
}

public class InternalDeliveryService : IInternalDeliveryService
{
    public void DeliverOrder(string orderId)
    {
        Console.WriteLine($"[Internal] Delivering order {orderId}");
    }

    public string GetDeliveryStatus(string orderId)
    {
        return $"[Internal] Order {orderId} delivered successfully.";
    }
}

public class ExternalLogisticsServiceA
{
    public void ShipItem(int itemId)
    {
        Console.WriteLine($"[Service A] Shipping item {itemId}");
    }

    public string TrackShipment(int shipmentId)
    {
        return $"[Service A] Shipment {shipmentId} in transit.";
    }
}

public class ExternalLogisticsServiceB
{
    public void SendPackage(string packageInfo)
    {
        Console.WriteLine($"[Service B] Sending package: {packageInfo}");
    }

    public string CheckPackageStatus(string trackingCode)
    {
        return $"[Service B] Package {trackingCode} delivered.";
    }
}

public class LogisticsAdapterA : IInternalDeliveryService
{
    private ExternalLogisticsServiceA _serviceA;
    public LogisticsAdapterA(ExternalLogisticsServiceA serviceA)
    {
        _serviceA = serviceA;
    }

    public void DeliverOrder(string orderId)
    {
        int id = int.Parse(orderId);
        _serviceA.ShipItem(id);
    }

    public string GetDeliveryStatus(string orderId)
    {
        int id = int.Parse(orderId);
        return _serviceA.TrackShipment(id);
    }
}

public class LogisticsAdapterB : IInternalDeliveryService
{
    private ExternalLogisticsServiceB _serviceB;
    public LogisticsAdapterB(ExternalLogisticsServiceB serviceB)
    {
        _serviceB = serviceB;
    }

    public void DeliverOrder(string orderId)
    {
        _serviceB.SendPackage(orderId);
    }

    public string GetDeliveryStatus(string orderId)
    {
        return _serviceB.CheckPackageStatus(orderId);
    }
}

public static class DeliveryServiceFactory
{
    public static IInternalDeliveryService GetService(string type)
    {
        if (type == "internal")
            return new InternalDeliveryService();
        else if (type == "A")
            return new LogisticsAdapterA(new ExternalLogisticsServiceA());
        else if (type == "B")
            return new LogisticsAdapterB(new ExternalLogisticsServiceB());
        else
            throw new Exception("Unknown delivery type");
    }
}


class Program
{
    static void Main()
    {
        Console.WriteLine(" Декоратор");
        IReport report = new SalesReport();
        report = new DateFilterDecorator(report, "2025-01-01", "2025-11-01");
        report = new SortingDecorator(report, "Amount");
        report = new CsvExportDecorator(report);
        Console.WriteLine(report.Generate());

        Console.WriteLine("\n Адаптер ");
        IInternalDeliveryService service1 = DeliveryServiceFactory.GetService("internal");
        service1.DeliverOrder("101");
        Console.WriteLine(service1.GetDeliveryStatus("101"));

        IInternalDeliveryService service2 = DeliveryServiceFactory.GetService("A");
        service2.DeliverOrder("202");
        Console.WriteLine(service2.GetDeliveryStatus("202"));

        IInternalDeliveryService service3 = DeliveryServiceFactory.GetService("B");
        service3.DeliverOrder("Order#303");
        Console.WriteLine(service3.GetDeliveryStatus("Order#303"));
    }
}
