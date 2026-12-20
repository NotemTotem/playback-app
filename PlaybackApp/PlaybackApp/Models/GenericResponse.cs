
using System.Collections.Generic;

namespace PlaybackApp.Models;

/// <summary>
/// This class exists to standardise error codes and messages across media servers, the application, etc.
/// </summary>
public class GenericResponse<T>
{

	public readonly bool IsSuccess;
	public readonly int Code;
	public readonly string? Message;
	public readonly T? Payload;

	public GenericResponse(int code, bool? isSuccess = null, string? customMessage = null, T? payload = default)
	{
		IsSuccess = isSuccess ?? (code >= 200 && code < 300);
		Code = code;
		Message = customMessage ?? (_statusMessages[code] ?? null);

		Payload = payload;
	}

	private readonly Dictionary<int, string> _statusMessages = new()
	{
		// Informational Responses
		[ 100 ] = "Continue", // This interim response indicates that the client should continue the request or ignore the response if the request is already finished
		[ 101 ] = "Switching Protocols", // This code is sent in response to an Upgrade request header from the client and indicates the protocol the server is switching to
		[ 103 ] = "Early Hints", // This status code is primarily intended to be used with the Link header, letting the user agent start preloading resources
		[ 200 ] = "Success", // Generic successful action
		[ 201 ] = "Created", // The request succeeded and a new resource was created
		[ 202 ] = "Accepted", // The request has been received but not yet acted upon
		[ 203 ] = "Non-Authoritative Information", // The returned metadata is not exactly the same as is available from the origin server, but is collected from a local or third-party copy
		[ 204 ] = "No Content", // There is no content to send for this request, but the headers are useful
		[ 205 ] = "Reset Content", // Tells the user agent to reset the document which sent this request
		[ 206 ] = "Partial Content", // This is used in response to a range request when the client has request a part or parts of a resource
		[ 207 ] = "Multi-Status", // Conveys information about multiple resources, for situations where multiple status codes might be appropriate
		[ 208 ] = "Already Reported", // Used inside a <dav:propstat> response element to avoid repeatedly enumerating the itnernal members of multiple bindings to the same collection
		[ 226 ] = "IM Used", // The server has fulfilled a GET request for the resource, and the response is a representation of the result of one or more instance-manipulations applied to the current instance
		[ 230 ] = "Modified", // The request succeeded and an existing resource was modified
		// Redirection Messages
		[ 300 ] = "Multiple Choices", // In agent-driven content negotiation, the request has more than one possible response and the user agent should choose one of them
		[ 301 ] = "Moved Permanently", // The URL of the requested resource has been changed permanently. The new URL is given in the response
		[ 302 ] = "Found", // The URI of the requested resource has been changed temporarily
		[ 303 ] = "See Other", // Used to direct the client to get the requested resource at another URI with a GET request
		[ 304 ] = "Not Modified", // This is used for caching purposes; it tells the client that the response has not been modified, so the client can use the cached version
		[ 307 ] = "Temporary Redirect", // The server sends this response to direct the cilent to get the requested resource at another URI with the same method
		[ 308 ] = "Permanent Redirect", // This means that the resource is now permanently located at another URI, specified by the Location response header. The user must not change the HTTP method used.
		// Client Error Responses
		[ 400 ] = "Bad Request", // The server cannot/will not process the request due to a client-side error
		[ 401 ] = "Unauthorised", // The client must authenticate itself
		[ 403 ] = "Forbidden", // The client does not have access rights to the content
		[ 404 ] = "Not Found", // The server cannot find the requested resource
		[ 405 ] = "Method Not Allowed", // The request method is known but not supported by the target resource
		[ 406 ] = "Not Acceptable", // This response is sent when the web server doesn't find any content that conforms to the criteria given by the user agent
		[ 407 ] = "Proxy Authentication Required", // This is similar to 401 Unauthorised, but authentication is needed to be done by a proxy
		[ 408 ] = "Request Timeout", // The response is sent on an idle connect
		[ 409 ] = "Conflict", // This response is sent when a request conflicts with the current state of the server
		[ 410 ] = "Gone", // This response is sent when the requested content has been permanently deleted from the server, with no forwarding address.
		[ 411 ] = "Length Required", // Server rejected the request because the Content-Length header is required but not defined
		[ 412 ] = "Precondition Failed", // The client has indicated preconditions in its headers which the server does not meet
		[ 413 ] = "Content Too Large", // The request body is larger than limits defined by the server
		[ 414 ] = "URI Too Long", // The URI requested by the client is longer than the server is willing to interpret
		[ 415 ] = "Unsupported Media Type", // The media format of the requested data is not supported by the server
		[ 416 ] = "Range Not Satisfiable", // The ranges specified by the Range header field in the request cannot be fulfilled
		[ 417 ] = "Expectation Failed", // This response code means the expectation indicated by the Expect request header field cannot be met by the server
		[ 418 ] = "I'm a teapot", // It's a teapot, byotch!
		[ 421 ] = "Misdirected Request", // The request was directed at a server that is not able to produce a response
		[ 422 ] = "Unprocessable Content", // The request was well-formed but was unable to be followed due to semantic errors
		[ 423 ] = "Locked", // The resource that is being accessed is locked
		[ 424 ] = "Failed Dependency", // The request failed due to failure of a previous request
		[ 425 ] = "Too Early", // Indicates that the server is unwilling to risk processing a request that might be replayed
		[ 426 ] = "Upgrade Required", // The server refuses to perform the request using the current protocol, but may be willing to do so after the client upgrades
		[ 428 ] = "Precondition Required", // The origin server requires the request to be condition
		[ 429 ] = "Too Many Requests", // The user has sent too many requests in a given amount of time
		[ 431 ] = "Request Header Fields Too Large", // The server is unwilling to process the request because its header fields are too large
		[ 440 ] = "Incorrect Parameter", // The client has attempted to send a request with an invalid query, header, or parameter
		[ 451 ] = "Unavailable For Legal Reasons", // The user agent requested a resource that cannot legally be provided
		// Server Error Responses
		[ 500 ] = "Internal Server Error", // The server has encountered a situation it does not know how to handle
		[ 501 ] = "Not Implemented", // The request method is not supported by the server
		[ 502 ] = "Bad Gateway", // The server, while working as a gateway to get a response, got an invalid response
		[ 503 ] = "Service Unavailable", // The server is not ready to handle the request
		[ 504 ] = "Gateway Timeout", // This error response is given when the server is acting as a gateway and cannot get a response in time
		[ 505 ] = "HTTP Version Not Supported", // The HTTP version used in the request is not supported by the server
		[ 506 ] = "Variant Also Negotiates", // The server has an internal configuration error
		[ 507 ] = "Insufficient Storage", // The method could not be performed on the resource because the server is unable to store the representation needed to successfully complete the request
		[ 508 ] = "Loop Detected", // The server detected an infinite loop while processing the request
		[ 510 ] = "Not Extended", // The client request declares a HTTP extension that should be used to process the request, but the extension is not supported
		[ 511 ] = "Network Authentication Required", // Indicates that the client needs to authenticate to gain network access
	};

}
