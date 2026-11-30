// Ported: all. Nothing left PORT?.
using System.Text;

public class CreateJson
{
	private StringBuilder json = new StringBuilder();

	public override string ToString()
	{
		return json.ToString();
	}

	public CreateJson Begin()
	{
		json.Clear();
		json.Append("{");
		return this;
	}

	public CreateJson End()
	{
		json.Remove(json.Length - 1, 1);
		json.Append("}");
		return this;
	}

	public CreateJson Join(string key, int value)
	{
		json.Append(string.Format("\"{0}\":{1}", key, value));
		json.Append(",");
		return this;
	}

	public CreateJson Join(string key, string value)
	{
		json.Append(string.Concat(new string[5] { "\"", key, "\":\"", value, "\"" }));
		json.Append(",");
		return this;
	}
}
