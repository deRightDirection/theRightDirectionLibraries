using FluentAssertions;
using Newtonsoft.Json;
using Shouldly;
using System.Security;
using theRightDirection;
using theRightDirection.Random;

namespace Library.Extensions;

public class StringExtensionsTest
{

    [Fact]
    public void RemoveSensitiveData3()
    {
        var data = "client_id=2xH0HOeJnbfcFPSp&grant_type=exchange_refresh_token&refresh_token=a3XQDHMZq0HAS8s-PEnHEYg..7kG5VKoFtNgRJFrkJEZoVhFldGjxbw3_r0WjP13ToYgSHmrH8L7_Fl7Nv-JY-zYxqXIix65r3n03iuyBZ35u92AEnP-5P1tITNhyJjk9r6ELmH9cNQD1MlIw_s6fwD05rCemcQEHWqjOkXEl4UyRDJM64lJYo72JCEROlOC2KJkfMzjKVDArm6vWPRNzwQkVRssJX5AnM-0cYALpuAqwz47wOTFd08ZSXzd5XFDdC2gJ1NxUfyHfzMu0X5tPGsz25bNtbNPI_u5DbyhSMS0fCe8ESVj_kCgouNCVAk8-FNgERkJlguaaRYVIlMJ9KqqHaLoPGMmiMOhT9G3Mgs1cF1KGmfUHbDDEqr1BpyDDAx4KVYuoFLVlhNXX4EK5764cllPQk3OO5hP5YpKY9_mMESFRwXc02AsyH5nFkzoN_2nR8Cu-n4GsWyjv3dmfC1abiv-9Mrp61M0uuV2a42FCcqfJ5UWtio4EYLJZ-NP57i3wyYt1NJWLTL6xbFMsysA.&redirect_uri=http%3A%2F%2Flocalhost%3A4200";
        var dataRemover = new SensitiveDataRemover(data);
        var masked = dataRemover.Remove();
        masked.Length.ShouldBeLessThan(data.Length);
    }

    [Fact]
    public void RemoveSensitiveData2()
    {
        var data = "{\"customerid\":\"123392810069099999\",\"name\":\"GeoWorx\",\"payperuse\":false,\"contractstart\":\"2024-01-31T23:00:00Z\",\"contractend\":\"0001-01-01T00:00:00\",\"connectors\":[],\"tasks\":[],\"transactions\":[],\"kadaster\":{\"id\":18,\"relatienummer\":\"0000484461\",\"isactive\":true,\"contactpersons\":[{\"id\":30,\"naam\":\"Teon de Witte\",\"telefoon\":\"0612345678\",\"email\":\"teon.dewitte@leeuwarden.nl\",\"isprimary\":true},{\"id\":32,\"naam\":\"functioneel beheer\",\"telefoon\":\"0612345678\",\"email\":\"fbgeo@leeuwarden.nl\",\"isprimary\":false}]},\"autocad\":{\"id\":0,\"clientid\":null,\"clientsecret\":null,\"accprojectid\":null,\"accfolderid\":null,\"isactive\":false,\"exportonlygeometrie\":true,\"hubname\":null,\"projectname\":null,\"foldername\":null,\"useautodeskconstructioncloud\":false},\"isvalidated\":true,\"istrial\":false,\"istest\":false,\"organisation\":{\"id\":8,\"customerid\":\"0\",\"name\":\"Gemeente Leeuwarden\",\"kvk\":\"59734817\",\"bagid\":\"0080200010085646\",\"street\":\"Oldehoofsterkerkhof\",\"housenumber\":2,\"houseletter\":\"\",\"housenumberextra\":\"\",\"city\":\"Leeuwarden\",\"postalcode\":\"8911DH\"},\"aanvraagmodule\":false,\"uploadmodule\":false}";
        var dataRemover = new SensitiveDataRemover(data);
        var masked = dataRemover.Remove();
        masked.Length.ShouldBeLessThan(data.Length);
    }

    [Fact]
    public void RemoveSensitiveData()
    {
        var json = File.ReadAllText(@"C:\Github\theRightDirectionLibraries\testdata\sensitivedata.json");
        json.Length.ShouldBe(1856);
        var masked = json.RemoveSensitiveData();
        masked.Length.ShouldBeLessThan(json.Length);
        masked.Length.ShouldBe(3299);
    }
    [Fact]
    public void MinifyJson()
    {
        var json = File.ReadAllText(@"C:\Github\theRightDirectionLibraries\testdata\PortalAnalyzer_item.json");
        json.Length.ShouldBe(3546);
        var minify = json.Minifiy();
        minify.Length.ShouldBeLessThan(json.Length);
        minify.Length.ShouldBe(3299);
    }

    [Theory(Skip = "04-01-2025 uitzoeken waarom dit handig is")]
    [InlineData("test.png", @"c:\")]
    public void AddRunningLocationToPathOfFile(string fileName, string expected)
    {
        var result = fileName.AddRunningLocationToPathOfFile();
        result.Should().Be(expected);
    }

    [Fact]
    public void PKCE_Code_Between_43_And_128_Characters()
    {
        var randomizer = new StringRandomizer(25);
        var randomText = randomizer.Next();
        var base64 = randomText.ToSHA256HashAsBase64();
        base64.Length.Should().BeInRange(43, 128);
    }

    [Fact]
    public void HasNoText_With_Null_Is_False()
    {
        string text = null;
        var result = text.HasNoText();
        result.Should().BeTrue();
    }

    [Fact]
    public void HasNoText_Is_Empty_Is_False()
    {
        string text = "";
        var result = text.HasNoText();
        result.Should().BeTrue();
    }

    [Fact]
    public void HasNoText_With_Spaces_Is_False()
    {
        string text = "   ";
        var result = text.HasNoText();
        result.Should().BeTrue();
    }

    [Fact]
    public void HasNoText_With_Text_Is_True()
    {
        string text = "Mannus";
        var result = text.HasNoText();
        result.Should().BeFalse();
    }

    [Fact]
    public void HasText_With_Null_Is_False()
    {
        string text = null;
        var result = text.HasText();
        result.Should().BeFalse();
    }

    [Fact]
    public void HasText_Is_Empty_Is_False()
    {
        string text = "";
        var result = text.HasText();
        result.Should().BeFalse();
    }

    [Fact]
    public void HasText_With_Spaces_Is_False()
    {
        string text = "   ";
        var result = text.HasText();
        result.Should().BeFalse();
    }

    [Fact]
    public void HasText_With_Text_Is_True()
    {
        string text = "Mannus";
        var result = text.HasText();
        result.Should().BeTrue();
    }

    [Fact]
    public void Remove_Special_Characters_With_Spaces_From_String()
    {
        var input = "Mannus   Etten";
        var result = input.RemoveSpecialCharactersFromString("_");
        result.Should().Be("Mannus___Etten");
    }

    [Fact]
    public void Remove_Special_Characters_From_String()
    {
        var input = "Mannus%^&$!Etten";
        var result = input.RemoveSpecialCharactersFromString();
        result.Should().Be("MannusEtten");
    }

    [Fact]
    public void Remove_Special_Characters_From_String_With_Replacement()
    {
        var input = "Mannus%^&$!Etten";
        var result = input.RemoveSpecialCharactersFromString("_");
        result.Should().Be("Mannus_____Etten");
    }

    [Fact]
    public void Remove_Special_Characters_From_String_With_Special_Character()
    {
        var input = "Mannus%^&$!Etten";
        var result = input.RemoveSpecialCharactersFromString("_", new[] { '$' });
        result.Should().Be("Mannus___$_Etten");
    }

    [Fact]
    public void Decrypt_With_Invalid_String()
    {
        var decryptText = "aby9qZ0pVNUrjTFIZWFz7Dngn6gJSkNsN8iqzX-A9hP1fThB6RN71u1KKl3-zqGvmt2CWHzft-YkDwHxM8PmHsIhMaRsRVw7rg7dn7ekMrIKgNZOdoIW_FpwfiEoq_uLCPA2h0QeIQMTlLOO5qbZAKscJt2qiCA_x1JjkWf0_MG7fASiHn3q1W8bCd98790Z5XvWq1tq0o7NGe43Z_O8Bb7SqyrFBMd_z12YpWryBab43-jfSz9g2eTvNl10lS9QEIhTVtVk4kiHhkxZBBRHppnEhyIW91Ri007hLa1xPGrnetricBWT-i9bBnWjnXxjd7nPF0DsehUjVbRtpezZz7vLg3UoAqIKaqLHVGFxhTjzs0OpMAIUi1KhGcU_snbvC_43xLnTtdpZNMIZow04jIFO8-sLWQ1Dl27f6bU5yJKx9gMGlObqwWcb7vy4wO2uG_1fBHo4EHPCXDODI8K9m5YHpkBdAacyKSvmUKr4yGQ.";
        var key = "Portal Genius";
        Assert.Throws<ArgumentException>(() => decryptText.Decrypt(key));
    }

    [Fact]
    public void ToSecureString_Gives_Error()
    {
        var code = "skul8NATH.hen1riss";
        var result = code.ToSecureString();
        result.Should().NotBeNull();
        var result2 = result.ToUnsecureString();
        result2.Should().Be(code);
    }

    //[Fact]
    //public void Decrypt_Does_Not_Cut_String()
    //{
    //    var json = "{\"CustomerName\":\"Defensie\",\"CustomerId\":\"fc584745-1347-4579-87d2-56e93ca1d998\",\"Type\":2,\"ExpirationDate\":\"2025-10-24T00:00:00\",\"AnalyzerLicense\":{\"Status\":3,\"NumberOfAllowedPortals\":10},\"OfflineUsage\":false}";
    //    var passPhase = "PortalGenius";
    //    var encrypted = json.Encrypt(passPhase);
    //    var result = encrypted.Decrypt(passPhase);
    //    result.Should().BeEquivalentTo(json);
    //}

    [Fact]
    public void IsValidJson()
    {
        var json =
            "[{\"name\":\"webhook1\",\"owner\":\"MannusEtten\",\"id\":2,\"globalId\":\"ba2f6e1e-75c1-4889-a00e-ee4d78b8d0c0\",\"tenantId\":27238,\"serviceId\":9,\"active\":false,\"hookUrl\":\"www.mannus.nl\",\"serviceUrl\":\"https://services.arcgis.com/v16XTZeIhHAZEpwh/arcgis/rest/services/punt_lijn_vlak/FeatureServer\",\"signatureKey\":\"\",\"format\":\"json\",\"serverGen\":17004,\"contentType\":\"application/x-www-form-urlencoded\",\"createdTime\":1633183581723,\"lastUpdatedTime\":1633183581723,\"changeTypes\":[\"All\"],\"scheduleInfo\":{\"name\":\"\",\"state\":\"enabled\",\"recurrenceInfo\":{\"frequency\":\"second\",\"interval\":20}}},{\"name\":\"webhook2\",\"owner\":\"MannusEtten\",\"id\":3,\"globalId\":\"b7b47c78-4b4d-463d-89b9-3ac0f632ee89\",\"tenantId\":27238,\"serviceId\":9,\"active\":false,\"hookUrl\":\"www.basketbalnieuws.nl\",\"serviceUrl\":\"https://services.arcgis.com/v16XTZeIhHAZEpwh/ArcGIS/rest/services/punt_lijn_vlak/FeatureServer\",\"signatureKey\":\"\",\"format\":\"json\",\"serverGen\":17004,\"contentType\":\"application/x-www-form-urlencoded\",\"createdTime\":1633183631181,\"lastUpdatedTime\":1633183735028,\"changeTypes\":[\"FeaturesCreated\",\"FeaturesUpdated\",\"FeaturesDeleted\"],\"scheduleInfo\":{\"name\":\"\",\"state\":\"enabled\",\"recurrenceInfo\":{\"frequency\":\"second\",\"interval\":20}}}]";
        json.IsValidJson().Should().BeTrue();
    }
    public class WebHooks
    {
        public List<WebHook> Hooks { get; set; }
    }

    public class WebHook
    {
        public string Name { get; set; }
    }

    [Fact]
    public void IsValidJsonWithType()
    {
        var json = "[{\"name\":\"webhook1\",\"owner\":\"MannusEtten\",\"id\":2,\"globalId\":\"ba2f6e1e-75c1-4889-a00e-ee4d78b8d0c0\",\"tenantId\":27238,\"serviceId\":9,\"active\":false,\"hookUrl\":\"www.mannus.nl\",\"serviceUrl\":\"https://services.arcgis.com/v16XTZeIhHAZEpwh/arcgis/rest/services/punt_lijn_vlak/FeatureServer\",\"signatureKey\":\"\",\"format\":\"json\",\"serverGen\":17004,\"contentType\":\"application/x-www-form-urlencoded\",\"createdTime\":1633183581723,\"lastUpdatedTime\":1633183581723,\"changeTypes\":[\"All\"],\"scheduleInfo\":{\"name\":\"\",\"state\":\"enabled\",\"recurrenceInfo\":{\"frequency\":\"second\",\"interval\":20}}},{\"name\":\"webhook2\",\"owner\":\"MannusEtten\",\"id\":3,\"globalId\":\"b7b47c78-4b4d-463d-89b9-3ac0f632ee89\",\"tenantId\":27238,\"serviceId\":9,\"active\":false,\"hookUrl\":\"www.basketbalnieuws.nl\",\"serviceUrl\":\"https://services.arcgis.com/v16XTZeIhHAZEpwh/ArcGIS/rest/services/punt_lijn_vlak/FeatureServer\",\"signatureKey\":\"\",\"format\":\"json\",\"serverGen\":17004,\"contentType\":\"application/x-www-form-urlencoded\",\"createdTime\":1633183631181,\"lastUpdatedTime\":1633183735028,\"changeTypes\":[\"FeaturesCreated\",\"FeaturesUpdated\",\"FeaturesDeleted\"],\"scheduleInfo\":{\"name\":\"\",\"state\":\"enabled\",\"recurrenceInfo\":{\"frequency\":\"second\",\"interval\":20}}}]";
        json.IsValidJson<List<WebHook>>().Should().BeTrue();
    }

    [Fact]
    public void EnterpriseUrl_Is_AlphaNumeric_And_Special_Character()
    {
        char[] chars2 = { ':', '.' };
        var url = "trdgis.svwxb2emmfbudlqtj25tgxyjla.frax.internal.cloudapp.net:7443";
        url.IsAlphaNumeric(chars2).Should().BeTrue();
    }

    [Fact]
    public void Null_To_UnSecureString()
    {
        var x = new SecureStringProperty();
        x.Name2.Should().BeNullOrEmpty();
    }

    [Fact]
    public void Null_To_SecureString()
    {
        var x = new SecureStringProperty();
        x.Name = null;
        x.Name.Should().BeNullOrEmpty();
    }

    [Fact]
    public void SplitAtCapitals_Works_Good()
    {
        var text = "MannusAndVerena";
        var result = text.SplitOnCapitalLetters();
        result.Should().Be("Mannus And Verena");
    }

    [Fact]
    public void SplitAtCapitals_Works_Not_On_A_String_With_No_Capitals()
    {
        var text = "mannusandverena";
        var result = text.SplitOnCapitalLetters();
        result.Should().Be("mannusandverena");
    }

    [Fact]
    public void SplitAtCapitals_Works_Not_On_A_String_With_Only_Capital_At_The_Beginning()
    {
        var text = "Mannusandverena";
        var result = text.SplitOnCapitalLetters();
        result.Should().Be("Mannusandverena");
    }

    [Fact]
    public void SplitAtCapitals_Works_Not_On_A_Empty_String()
    {
        var text = "";
        var result = text.SplitOnCapitalLetters();
        result.Should().Be("");
    }

    [Fact]
    public void SplitAtCapitals_Works_Not_On_A_Null_String()
    {
        string text = null;
        var result = text.SplitOnCapitalLetters();
        result.Should().Be("");
    }

    [Fact]
    public void IsValidJson_Is_False1()
    {
        string json = "{abc";
        var result = json.IsValidJson();
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValidJson_Is_False2()
    {
        string json = "[{abc]";
        var result = json.IsValidJson();
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValidJson_Is_True2()
    {
        string json = "{\"component\":1,\"releaseDate\":\"2020-12-21T00:00:00+01:00\",\"versionNumber\":{\"major\":2021,\"minor\":2,\"build\":0,\"revision\":-1,\"majorRevision\":-1,\"minorRevision\":-1},\"preRelease\":false}";
        var result = json.IsValidJson();
        result.Should().BeTrue();
    }

    [Fact]
    public void IsValidJson_Is_True()
    {
        string json = "{\"component\":1,\"releaseDate\":\"2020-12-21T00:00:00+01:00\",\"versionNumber\":{\"major\":2021,\"minor\":2,\"build\":0,\"revision\":-1,\"majorRevision\":-1,\"minorRevision\":-1},\"preRelease\":false}";
        var result = json.IsValidJson<JsonClass>();
        result.Should().BeTrue();
    }

    [Fact]
    public void Empty_String_ToSecureString()
    {
        var result = string.Empty.ToSecureString();
        result.Length.Should().Be(0);
    }
}

internal class JsonClass
{
    public JsonClassComponent Component { get; set; }
    public DateTime ReleaseDate { get; set; }

    [JsonIgnore]
    public Version VersionNumber { get; set; }

    public bool PreRelease { get; set; }
}

public enum JsonClassComponent
{
    /// <summary>
    /// Foutieve waarde
    /// </summary>
    Unknown,

    /// <summary>
    /// WPF-desktop applicatie
    /// </summary>
    Desktop
}

public class SecureStringProperty
{
    private SecureString _name, _name2;

    public string Name
    {
        get => _name.ToUnsecureString();
        set => _name = value.ToSecureString(false, true);
    }

    public string Name2
    {
        get => _name2.ToUnsecureString();
    }
}