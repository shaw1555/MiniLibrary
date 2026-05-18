using MiniLibrary.Application;
using MiniLibrary.Application.Catalog;
using MiniLibrary.Application.Copies;
using MiniLibrary.Application.Lending;
using MiniLibrary.Application.Members;
using MiniLibrary.Domain.Errors;
using MiniLibrary.Domain.Repositories;
using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Cli;

public sealed class CliApp
{
    private readonly RegisterMemberHandler _registerMember;
    private readonly AddCatalogBookHandler _addCatalogBook;
    private readonly AddBookCopyHandler _addBookCopy;
    private readonly LendCopyHandler _lendCopy;
    private readonly ReturnCopyHandler _returnCopy;
    private readonly IBookCopyRepository _copies;

    public CliApp(
        RegisterMemberHandler registerMember,
        AddCatalogBookHandler addCatalogBook,
        AddBookCopyHandler addBookCopy,
        LendCopyHandler lendCopy,
        ReturnCopyHandler returnCopy,
        IBookCopyRepository copies)
    {
        _registerMember = registerMember;
        _addCatalogBook = addCatalogBook;
        _addBookCopy = addBookCopy;
        _lendCopy = lendCopy;
        _returnCopy = returnCopy;
        _copies = copies;
    }

    public async Task<int> RunAsync(string[] args)
    {
        if (args.Length == 0 || args[0] is "-h" or "--help" or "help")
        {
            PrintHelp();
            return 0;
        }

        try
        {
            return args[0] switch
            {
                "register-member" => await RegisterMember(args),
                "add-book" => await AddBook(args),
                "add-copy" => await AddCopy(args),
                "lend" => await Lend(args),
                "return" => await Return(args),
                "status" => await Status(args),
                _ => UnknownCommand(args[0])
            };
        }
        catch (NotFoundException ex)
        {
            Console.Error.WriteLine($"Not found: {ex.Message}");
            return 1;
        }
        catch (DomainException ex)
        {
            Console.Error.WriteLine($"Rule violation: {ex.Message}");
            return 1;
        }
    }

    private async Task<int> RegisterMember(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Usage: register-member <name>");
            return 1;
        }

        var id = await _registerMember.HandleAsync(new RegisterMemberCommand(args[1]));
        Console.WriteLine($"Member registered. Id: {id}");
        return 0;
    }

    private async Task<int> AddBook(string[] args)
    {
        if (args.Length < 3)
        {
            Console.Error.WriteLine("Usage: add-book <isbn> <title>");
            return 1;
        }

        var id = await _addCatalogBook.HandleAsync(new AddCatalogBookCommand(args[1], args[2]));
        Console.WriteLine($"Catalog book added. Id: {id}");
        return 0;
    }

    private async Task<int> AddCopy(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Usage: add-copy <catalogBookId>");
            return 1;
        }

        var id = await _addBookCopy.HandleAsync(new AddBookCopyCommand(args[1]));
        Console.WriteLine($"Copy added. Id: {id}");
        return 0;
    }

    private async Task<int> Lend(string[] args)
    {
        if (args.Length < 4)
        {
            Console.Error.WriteLine("Usage: lend <copyId> <memberId> <dueDate YYYY-MM-DD>");
            return 1;
        }

        await _lendCopy.HandleAsync(new LendCopyCommand(args[1], args[2], args[3]));
        Console.WriteLine("Copy lent.");
        return 0;
    }

    private async Task<int> Return(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Usage: return <copyId>");
            return 1;
        }

        await _returnCopy.HandleAsync(new ReturnCopyCommand(args[1]));
        Console.WriteLine("Copy returned.");
        return 0;
    }

    private async Task<int> Status(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Usage: status <copyId>");
            return 1;
        }

        var copy = await _copies.GetByIdAsync(CopyId.Create(args[1]));
        if (copy is null)
        {
            Console.Error.WriteLine("Copy not found.");
            return 1;
        }

        if (copy.IsAvailable)
        {
            Console.WriteLine("Status: Available");
        }
        else
        {
            var loan = copy.ActiveLoan!;
            Console.WriteLine("Status: On loan");
            Console.WriteLine($"  Member: {loan.MemberId}");
            Console.WriteLine($"  Due: {loan.DueDate}");
            Console.WriteLine($"  Lent on: {loan.LentOn}");
        }

        return 0;
    }

    private static int UnknownCommand(string command)
    {
        Console.Error.WriteLine($"Unknown command: {command}");
        PrintHelp();
        return 1;
    }

    private static void PrintHelp()
    {
        Console.WriteLine("""
            Mini Library CLI (in-memory storage)

            Commands:
              register-member <name>
              add-book <isbn> <title>
              add-copy <catalogBookId>
              lend <copyId> <memberId> <dueDate>
              return <copyId>
              status <copyId>
              help
            """);
    }
}
