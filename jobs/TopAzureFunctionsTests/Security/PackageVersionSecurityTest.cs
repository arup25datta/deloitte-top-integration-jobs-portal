using System.Diagnostics;
using System.Xml.Linq;

namespace TopAzureFunctions.Tests.Security
{
    /// <summary>
    /// Validates that vulnerable transitive dependencies of TopAzureFunctions are
    /// pinned to versions that resolve the Snyk CVEs listed in WI-7509811.
    ///
    /// AC1 coverage: Identifies the vulnerable package(s) and dependency path(s)
    /// for each listed CVE and confirms they are updated to supported fixed versions.
    ///
    /// Two-layer assertion per crypto package:
    ///   Layer 1 — Configuration: Directory.Packages.props declares >= 10.0.13.
    ///   Layer 2 — Resolution: FileVersion of the assembly loaded at runtime is >= 10.0.13,
    ///             confirming NuGet actually resolved to the patched version (not just configured it).
    ///
    /// Vulnerable packages resolved to 10.0.13 fix the following advisories:
    ///   System.Security.Cryptography.Pkcs:
    ///     GHSA-846f-f764-76mx (High)     — CVE-2026-96959
    ///     GHSA-2fmv-rv2c-59x7 (Moderate) — CVE-2026-70162
    ///   System.Security.Cryptography.Xml:
    ///     GHSA-7hqp-7c5m-4vq6 (High)    — CVE-2026-84008
    ///     GHSA-c399-9853-6jmj (High)    — CVE-2026-96958
    ///     GHSA-r955-8q5j-3h83 (High)    — CVE-2026-96960
    /// </summary>
    public class PackageVersionSecurityTest
    {
        private static readonly Version MinimumSafeVersion = new Version("10.0.13");

        private static readonly string DirectoryPackagesPropsPath = FindPropsFile();

        [Fact]
        public void SystemSecurityCryptographyPkcs_MustBeAtLeast_10_0_13()
        {
            // Layer 1: declared version in Central Package Management config
            var declared = GetPackageVersionFromProps("System.Security.Cryptography.Pkcs");
            Assert.NotNull(declared);
            Assert.True(
                new Version(declared) >= MinimumSafeVersion,
                $"Directory.Packages.props declares System.Security.Cryptography.Pkcs at {declared} " +
                $"but must be >= {MinimumSafeVersion} to resolve GHSA-846f-f764-76mx (CVE-2026-96959) " +
                $"and GHSA-2fmv-rv2c-59x7 (CVE-2026-70162).");

            // Layer 2: file version of the assembly NuGet actually resolved at build time
            var resolved = GetAssemblyFileVersion(typeof(System.Security.Cryptography.Pkcs.SignedCms));
            Assert.True(
                resolved >= MinimumSafeVersion,
                $"Runtime assembly System.Security.Cryptography.Pkcs resolved to file version {resolved} " +
                $"but must be >= {MinimumSafeVersion}. " +
                $"Check for a VersionOverride or ManagePackageVersionsCentrally=false in the project.");
        }

        [Fact]
        public void SystemSecurityCryptographyXml_MustBeAtLeast_10_0_13()
        {
            // Layer 1: declared version in Central Package Management config
            var declared = GetPackageVersionFromProps("System.Security.Cryptography.Xml");
            Assert.NotNull(declared);
            Assert.True(
                new Version(declared) >= MinimumSafeVersion,
                $"Directory.Packages.props declares System.Security.Cryptography.Xml at {declared} " +
                $"but must be >= {MinimumSafeVersion} to resolve GHSA-7hqp-7c5m-4vq6 (CVE-2026-84008), " +
                $"GHSA-c399-9853-6jmj (CVE-2026-96958), and GHSA-r955-8q5j-3h83 (CVE-2026-96960).");

            // Layer 2: file version of the assembly NuGet actually resolved at build time
            var resolved = GetAssemblyFileVersion(typeof(System.Security.Cryptography.Xml.SignedXml));
            Assert.True(
                resolved >= MinimumSafeVersion,
                $"Runtime assembly System.Security.Cryptography.Xml resolved to file version {resolved} " +
                $"but must be >= {MinimumSafeVersion}. " +
                $"Check for a VersionOverride or ManagePackageVersionsCentrally=false in the project.");
        }

        [Fact]
        public void MicrosoftAspNetCoreDataProtection_MustBeAtLeast_10_0_13()
        {
            var declared = GetPackageVersionFromProps("Microsoft.AspNetCore.DataProtection");
            Assert.NotNull(declared);
            Assert.True(
                new Version(declared) >= MinimumSafeVersion,
                $"Directory.Packages.props declares Microsoft.AspNetCore.DataProtection at {declared} " +
                $"but must be >= {MinimumSafeVersion} to transitively pull in fixed cryptography packages.");
        }

        // Reads the PE FileVersion (x.y.z) from the assembly that contains the given anchor type.
        // FileVersion reflects the NuGet package version for OOB packages and is reliable across
        // .NET versions. AssemblyVersion is intentionally major-only (e.g. 10.0.0.0) for binding
        // compatibility and cannot be used to distinguish patch releases.
        private static Version GetAssemblyFileVersion(Type anchorType)
        {
            var location = anchorType.Assembly.Location;
            if (string.IsNullOrEmpty(location))
                throw new InvalidOperationException(
                    $"Assembly location unavailable for {anchorType.Assembly.GetName().Name} — " +
                    "single-file publish or in-memory assembly; cannot verify resolved file version.");

            var fvi = FileVersionInfo.GetVersionInfo(location);
            return new Version(fvi.FileMajorPart, fvi.FileMinorPart, fvi.FileBuildPart);
        }

        // Walks up from AppContext.BaseDirectory until Directory.Packages.props is found.
        // This is resilient to custom OutputPath, alternative TFMs, and publish scenarios —
        // unlike hardcoding a fixed number of ".." hops from the build output directory.
        private static string FindPropsFile()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                var candidate = Path.Combine(dir.FullName, "Directory.Packages.props");
                if (File.Exists(candidate))
                    return candidate;
                dir = dir.Parent;
            }
            throw new FileNotFoundException(
                "Directory.Packages.props not found walking up from: " + AppContext.BaseDirectory);
        }

        private static string? GetPackageVersionFromProps(string packageId)
        {
            var doc = XDocument.Load(DirectoryPackagesPropsPath);
            return doc
                .Descendants("PackageVersion")
                .FirstOrDefault(el =>
                    string.Equals(
                        el.Attribute("Include")?.Value,
                        packageId,
                        StringComparison.OrdinalIgnoreCase))
                ?.Attribute("Version")?.Value;
        }
    }
}
