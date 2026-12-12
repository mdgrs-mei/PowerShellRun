Describe 'FontColor' {
    BeforeEach {
        Import-Module $PSScriptRoot/../../module/PowerShellRun -Force
    }

    It 'is set by a preset name' {
        $option = Get-PSRunDefaultSelectorOption
        $theme = $option.Theme
        $theme.DefaultForegroundColor = 'Black'
        $theme.DefaultForegroundColor -eq [PowerShellRun.FontColor]::Black | Should -BeTrue
    }

    It 'is set by a hex string' {
        $hex = '#20F230'
        $option = Get-PSRunDefaultSelectorOption
        $theme = $option.Theme
        $theme.DefaultForegroundColor = $hex
    }

    It 'is set by an escape sequence' {
        $option = Get-PSRunDefaultSelectorOption
        $theme = $option.Theme
        $theme.DefaultForegroundColor = $PSStyle.Foreground.Yellow
    }

    It 'should throw with an invalid string' {
        $option = Get-PSRunDefaultSelectorOption
        $theme = $option.Theme
        { $theme.DefaultForegroundColor = 'abcdef' } | Should -Throw
    }

    AfterEach {
        Remove-Module PowerShellRun -Force
    }
}
